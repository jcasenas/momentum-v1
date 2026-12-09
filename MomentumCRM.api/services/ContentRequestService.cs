using MomentumCRM.domain.dtos;
using MomentumCRM.domain.entities;
using MomentumCRM.domain.enums;
using MomentumCRM.domain.rules;
using MomentumCRM.infrastructure.data;
using MomentumCRM.infrastructure.repositories;

namespace MomentumCRM.api.services
{
    // Content requests for the logged-in user's tenant.
    // Admin and Manager create them; whoever requested one (or an Admin) can change or cancel it while it is
    // Pending; only Admin approves or rejects. Managers only work with customers of their own branch.
    public class ContentRequestService
    {
        private readonly UserSession _session;
        private readonly ContentRequestRepository _repo;

        public ContentRequestService(TenantCrmDbContext ctx, UserSession session)
        {
            _session = session;
            _repo = new ContentRequestRepository(ctx);
        }

        private int? EffectiveBranch(int? requestedBranchId)
        {
            return _session.Role == Role.Admin ? requestedBranchId : _session.BranchId;
        }

        private bool InScope(Customer? c)
        {
            return c != null && (_session.Role == Role.Admin || c.BranchId == _session.BranchId);
        }

        private bool CanChange(ContentRequest r)
        {
            return _session.Role == Role.Admin || r.RequestedById == _session.EmployeeId;
        }

        public List<ContentRequestDto> List(int? branchId)
        {
            return _repo.GetAll(EffectiveBranch(branchId)).Select(ToDto).ToList();
        }

        public List<CustomerOptionDto> Customers()
        {
            return _repo.GetActiveCustomers(EffectiveBranch(null));
        }

        public int PendingCount(int? branchId)
        {
            return _repo.CountPending(EffectiveBranch(branchId));
        }

        // Returns the new id, or null with the problems in errors
        public int? Create(ContentRequestDto dto, List<string> errors)
        {
            Check(dto, errors);
            if (errors.Count > 0) return null;

            return _repo.Add(new ContentRequest
            {
                CustomerId = dto.CustomerId,
                RequestedById = _session.EmployeeId,      // from the token, never from the screen
                Brief = dto.Brief.Trim(),
                DueDate = dto.DueDate?.Date,
                Platforms = dto.Platforms.Distinct().Select(p => new ContentRequestPlatform { Platform = p }).ToList()
            });
        }

        // Changing a Rejected request sends it back for approval. false = not found.
        public bool Update(int requestId, ContentRequestDto dto, List<string> errors)
        {
            var r = _repo.Find(requestId);
            if (r == null || !InScope(r.Customer)) return false;

            if (!CanChange(r))
            {
                errors.Add("Only the person who requested it, or an Admin, can change it.");
                return true;
            }
            if (r.Status != ContentRequestStatus.Pending && r.Status != ContentRequestStatus.Rejected)
            {
                errors.Add("Only a pending or rejected request can be changed.");
                return true;
            }

            Check(dto, errors);
            if (errors.Count > 0) return true;

            r.CustomerId = dto.CustomerId;
            r.Brief = dto.Brief.Trim();
            r.DueDate = dto.DueDate?.Date;
            SyncPlatforms(r, dto.Platforms.Distinct().ToList());
            r.Status = ContentRequestStatus.Pending;
            r.ReviewedById = null;
            r.ReviewedAt = null;
            r.ReviewNote = null;
            r.UpdatedAt = DateTime.UtcNow;
            r.IsSynced = false;
            _repo.Save();
            return true;
        }

        // Keep the platforms that stay, add the new ones, remove the rest
        private static void SyncPlatforms(ContentRequest r, List<Platform> wanted)
        {
            foreach (var row in r.Platforms.Where(p => !wanted.Contains(p.Platform)).ToList())
                r.Platforms.Remove(row);

            foreach (var platform in wanted)
                if (!r.Platforms.Any(p => p.Platform == platform))
                    r.Platforms.Add(new ContentRequestPlatform { Platform = platform });
        }

        public bool Cancel(int requestId, List<string> errors)
        {
            var r = _repo.Find(requestId);
            if (r == null || !InScope(r.Customer)) return false;

            if (!CanChange(r))
                errors.Add("Only the person who requested it, or an Admin, can cancel it.");
            else if (r.Status != ContentRequestStatus.Pending)
                errors.Add("Only a pending request can be cancelled.");
            if (errors.Count > 0) return true;

            r.Status = ContentRequestStatus.Cancelled;
            r.UpdatedAt = DateTime.UtcNow;
            r.IsSynced = false;
            _repo.Save();
            return true;
        }

        // The controller only lets an Admin in. A request can only be reviewed once.
        public bool Review(int requestId, ReviewRequest review, List<string> errors)
        {
            var r = _repo.Find(requestId);
            if (r == null || !InScope(r.Customer)) return false;

            errors.AddRange(ContentRequestRules.ValidateReview(review));
            if (errors.Count == 0 && r.Status != ContentRequestStatus.Pending)
                errors.Add("This request has already been reviewed or was cancelled.");
            if (errors.Count == 0 && review.Approve && r.Customer?.Status != CustomerStatus.Active)
                errors.Add("Work for this customer is paused or ended, so the request can't be approved right now.");
            if (errors.Count > 0) return true;

            r.Status = review.Approve ? ContentRequestStatus.Approved : ContentRequestStatus.Rejected;
            r.ReviewedById = _session.EmployeeId;
            r.ReviewedAt = DateTime.UtcNow;
            r.ReviewNote = string.IsNullOrWhiteSpace(review.Note) ? null : review.Note.Trim();
            r.UpdatedAt = DateTime.UtcNow;
            r.IsSynced = false;
            _repo.Save();
            return true;
        }

        private void Check(ContentRequestDto dto, List<string> errors)
        {
            errors.AddRange(ContentRequestRules.Validate(dto, DateTime.Today));
            if (dto.Platforms == null) dto.Platforms = new List<Platform>();
            if (dto.Platforms.Any(p => !Enum.IsDefined(typeof(Platform), p))) errors.Add("Select a valid platform.");
            if (errors.Count > 0) return;

            var customer = _repo.FindCustomer(dto.CustomerId);
            if (!InScope(customer))
                errors.Add("Select a valid customer.");
            else if (customer!.Status != CustomerStatus.Active)
                errors.Add("Only Active customers can have content requests.");
        }

        private static ContentRequestDto ToDto(ContentRequest r)
        {
            return new ContentRequestDto
            {
                ContentRequestId = r.ContentRequestId,
                CustomerId = r.CustomerId,
                CustomerName = r.Customer?.Name ?? "",
                Brief = r.Brief,
                DueDate = r.DueDate,
                Platforms = r.Platforms.Select(p => p.Platform).OrderBy(p => p).ToList(),
                Status = r.Status,
                RequestedById = r.RequestedById,
                RequestedByName = r.RequestedBy?.FullName ?? "",
                CreatedAt = r.CreatedAt,
                ReviewedByName = r.ReviewedBy?.FullName,
                ReviewedAt = r.ReviewedAt,
                ReviewNote = r.ReviewNote
            };
        }
    }
}