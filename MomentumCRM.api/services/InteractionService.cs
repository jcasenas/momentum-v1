using MomentumCRM.domain.dtos;
using MomentumCRM.domain.entities;
using MomentumCRM.domain.enums;
using MomentumCRM.infrastructure.data;
using MomentumCRM.infrastructure.repositories;

namespace MomentumCRM.api.services
{
    // Saves Inquiries, Complaints and Feedback for the logged-in user's tenant. One service, three kinds.
    // Validation is in MomentumCRM.domain.rules.InteractionRules.
    public class InteractionService
    {
        private readonly UserSession _session;
        private readonly InteractionRepository _interactions;
        private readonly CustomerRepository _customers;

        public InteractionService(TenantCrmDbContext ctx, UserSession session)
        {
            _session = session;
            _interactions = new InteractionRepository(ctx);
            _customers = new CustomerRepository(ctx);
        }

        // Admin can look at any branch (or all). Managers and Staff only ever see their own branch.
        private int? EffectiveBranch(int? requestedBranchId)
        {
            return _session.Role == Role.Admin ? requestedBranchId : _session.BranchId;
        }

        public List<InteractionDto> List(InteractionKind kind, int? branchId, bool archived)
        {
            var list = _interactions.GetAll(kind, EffectiveBranch(branchId), archived);

            // Staff only see the records they logged themselves
            if (_session.Role == Role.Staff)
                list = list.Where(i => i.LoggedById == _session.EmployeeId).ToList();

            return list.Select(ToDto).ToList();
        }

        public List<CustomerOptionDto> GetCustomerOptions(InteractionKind kind)
        {
            return _customers.GetOptions(kind == InteractionKind.Inquiry, EffectiveBranch(null));
        }

        public int Add(InteractionKind kind, InteractionDto dto)
        {
            var x = new CustomerInteraction
            {
                CustomerId = dto.CustomerId,
                Type = kind.ToType(),
                Sentiment = kind.ToSentiment(),
                Rating = dto.Rating,
                Subject = dto.Subject.Trim(),
                Details = dto.Details,
                Status = dto.Status,
                ResolutionNote = dto.ResolutionNote,
                LoggedById = _session.EmployeeId      // from the token, never from the screen
            };
            ApplyResolution(x);
            return _interactions.Add(x);
        }

        // Staff can only change records they logged themselves. Managers and Admins can change any.
        private bool CanModify(CustomerInteraction x)
        {
            return _session.Role != Role.Staff || x.LoggedById == _session.EmployeeId;
        }

        // false = not found, or forbidden (then forbidden is true)
        public bool Update(int interactionId, InteractionDto dto, out bool forbidden)
        {
            forbidden = false;
            var x = _interactions.Find(interactionId);
            if (x == null) return false;
            if (!CanModify(x)) { forbidden = true; return false; }

            x.CustomerId = dto.CustomerId;
            x.Rating = dto.Rating;
            x.Subject = dto.Subject.Trim();
            x.Details = dto.Details;
            x.Status = dto.Status;
            x.ResolutionNote = dto.ResolutionNote;
            ApplyResolution(x);

            x.UpdatedAt = DateTime.UtcNow;
            x.IsSynced = false;
            _interactions.Save();
            return true;
        }

        // Records are never removed: archiving hides them, restoring brings them back
        public bool SetArchived(int interactionId, bool archived, out bool forbidden)
        {
            forbidden = false;
            var x = _interactions.Find(interactionId);
            if (x == null) return false;
            if (!CanModify(x)) { forbidden = true; return false; }

            x.IsArchived = archived;
            x.UpdatedAt = DateTime.UtcNow;
            x.IsSynced = false;
            _interactions.Save();
            return true;
        }

        // Resolved records remember who closed them and when; anything else clears it
        private void ApplyResolution(CustomerInteraction x)
        {
            if (x.Status == InteractionStatus.Resolved)
            {
                x.ResolvedById ??= _session.EmployeeId;
                x.ResolvedAt ??= DateTime.UtcNow;
            }
            else
            {
                x.ResolvedById = null;
                x.ResolvedAt = null;
                x.ResolutionNote = null;
            }
        }

        private static InteractionDto ToDto(CustomerInteraction x)
        {
            return new InteractionDto
            {
                InteractionId = x.InteractionId,
                CustomerId = x.CustomerId,
                CustomerName = x.Customer?.Name ?? "",
                Type = x.Type,
                Sentiment = x.Sentiment,
                Rating = x.Rating,
                Subject = x.Subject,
                Details = x.Details,
                Status = x.Status,
                LoggedById = x.LoggedById,
                LoggedByName = x.LoggedBy?.FullName ?? "",
                DateLogged = x.DateLogged,
                ResolvedByName = x.ResolvedBy?.FullName,
                ResolvedAt = x.ResolvedAt,
                ResolutionNote = x.ResolutionNote,
                IsArchived = x.IsArchived
            };
        }
    }
}