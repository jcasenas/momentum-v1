using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using MomentumCRM.api.services;
using MomentumCRM.domain.dtos;
using MomentumCRM.domain.entities;
using MomentumCRM.domain.enums;
using MomentumCRM.domain.rules;
using MomentumCRM.infrastructure.data;
using MomentumCRM.infrastructure.repositories;

namespace MomentumCRM.api.Controllers
{
    // Content requests for the logged-in user's tenant. The logic lives here, over the repository.
    // Admin and Manager create them; whoever requested one (or an Admin) can change or cancel it while it is
    // Pending; only Admin approves or rejects. Managers only work with customers of their own branch.
    [ApiController]
    [Authorize]
    [Route("api/content-requests")]
    public class ContentRequestsController : ControllerBase
    {
        private readonly TenantDbContextFactory _tenants;

        public ContentRequestsController(TenantDbContextFactory tenants)
        {
            _tenants = tenants;
        }

        // GET api/content-requests?branchId=2
        [HttpGet]
        public ActionResult<List<ContentRequest>> List(int? branchId)
        {
            var session = TokenService.ReadSession(User);
            if (session.Role == Role.Staff) return Forbid();

            using var ctx = _tenants.Create(session.CompanyCode, session.ServerName, session.DatabaseName);
            var repo = new ContentRequestRepository(ctx);
            return repo.GetAll(EffectiveBranch(session, branchId)).Select(ForScreen).ToList();
        }

        // GET api/content-requests/customers   (Active customers for the dropdown: only CustomerId and Name are filled)
        [HttpGet("customers")]
        public ActionResult<List<Customer>> Customers()
        {
            var session = TokenService.ReadSession(User);
            if (session.Role == Role.Staff) return Forbid();

            using var ctx = _tenants.Create(session.CompanyCode, session.ServerName, session.DatabaseName);
            var repo = new ContentRequestRepository(ctx);
            return repo.GetActiveCustomers(EffectiveBranch(session, null));
        }

        // GET api/content-requests/pending-count?branchId=2   (the number on the menu)
        [HttpGet("pending-count")]
        public ActionResult<int> PendingCount(int? branchId)
        {
            var session = TokenService.ReadSession(User);
            if (session.Role == Role.Staff) return Forbid();

            using var ctx = _tenants.Create(session.CompanyCode, session.ServerName, session.DatabaseName);
            var repo = new ContentRequestRepository(ctx);
            return repo.CountPending(EffectiveBranch(session, branchId));
        }

        // POST api/content-requests   (returns the new id)
        // The screen sends CustomerId, Brief, DueDate and the suggested Platforms. Everything else is set here.
        [HttpPost]
        public ActionResult<int> Create(ContentRequest request)
        {
            var session = TokenService.ReadSession(User);
            if (session.Role == Role.Staff) return Forbid();

            using var ctx = _tenants.Create(session.CompanyCode, session.ServerName, session.DatabaseName);
            var repo = new ContentRequestRepository(ctx);

            var errors = Check(session, repo, request);
            if (errors.Count > 0) return BadRequest(new ErrorResponse { Errors = errors });

            return repo.Add(new ContentRequest
            {
                CustomerId = request.CustomerId,
                RequestedById = session.EmployeeId,      // from the token, never from the screen
                Brief = request.Brief.Trim(),
                DueDate = request.DueDate?.Date,
                Platforms = WantedPlatforms(request).Select(p => new ContentRequestPlatform { Platform = p }).ToList()
            });
        }

        // PUT api/content-requests/8   (changing a Rejected request sends it back for approval)
        [HttpPut("{id}")]
        public IActionResult Update(int id, ContentRequest request)
        {
            var session = TokenService.ReadSession(User);
            if (session.Role == Role.Staff) return Forbid();

            using var ctx = _tenants.Create(session.CompanyCode, session.ServerName, session.DatabaseName);
            var repo = new ContentRequestRepository(ctx);

            var r = repo.Find(id);
            if (r == null || !InScope(session, r.Customer)) return NotFound();

            var errors = new List<string>();
            if (!CanChange(session, r))
                errors.Add("Only the person who requested it, or an Admin, can change it.");
            else if (r.Status != ContentRequestStatus.Pending && r.Status != ContentRequestStatus.Rejected)
                errors.Add("Only a pending or rejected request can be changed.");
            else
                errors.AddRange(Check(session, repo, request));
            if (errors.Count > 0) return BadRequest(new ErrorResponse { Errors = errors });

            r.CustomerId = request.CustomerId;
            r.Brief = request.Brief.Trim();
            r.DueDate = request.DueDate?.Date;
            SyncPlatforms(r, WantedPlatforms(request));
            r.Status = ContentRequestStatus.Pending;
            r.ReviewedById = null;
            r.ReviewedAt = null;
            r.ReviewNote = null;
            r.UpdatedAt = DateTime.UtcNow;
            r.IsSynced = false;
            repo.Save();
            return NoContent();
        }

        // PUT api/content-requests/8/cancel
        [HttpPut("{id}/cancel")]
        public IActionResult Cancel(int id)
        {
            var session = TokenService.ReadSession(User);
            if (session.Role == Role.Staff) return Forbid();

            using var ctx = _tenants.Create(session.CompanyCode, session.ServerName, session.DatabaseName);
            var repo = new ContentRequestRepository(ctx);

            var r = repo.Find(id);
            if (r == null || !InScope(session, r.Customer)) return NotFound();

            var errors = new List<string>();
            if (!CanChange(session, r))
                errors.Add("Only the person who requested it, or an Admin, can cancel it.");
            else if (r.Status != ContentRequestStatus.Pending)
                errors.Add("Only a pending request can be cancelled.");
            if (errors.Count > 0) return BadRequest(new ErrorResponse { Errors = errors });

            r.Status = ContentRequestStatus.Cancelled;
            r.UpdatedAt = DateTime.UtcNow;
            r.IsSynced = false;
            repo.Save();
            return NoContent();
        }

        // PUT api/content-requests/8/review   body: a ContentRequest with Status = Approved or Rejected and ReviewNote
        // Admin only. A request can only be reviewed once.
        [HttpPut("{id}/review")]
        public IActionResult Review(int id, ContentRequest review)
        {
            var session = TokenService.ReadSession(User);
            if (session.Role != Role.Admin) return Forbid();

            using var ctx = _tenants.Create(session.CompanyCode, session.ServerName, session.DatabaseName);
            var repo = new ContentRequestRepository(ctx);

            var r = repo.Find(id);
            if (r == null || !InScope(session, r.Customer)) return NotFound();

            bool approve = review.Status == ContentRequestStatus.Approved;
            var errors = ContentRequestRules.ValidateReview(review.Status, review.ReviewNote);
            if (errors.Count == 0 && r.Status != ContentRequestStatus.Pending)
                errors.Add("This request has already been reviewed or was cancelled.");
            if (errors.Count == 0 && approve && r.Customer?.Status != CustomerStatus.Active)
                errors.Add("Work for this customer is paused or ended, so the request can't be approved right now.");
            if (errors.Count > 0) return BadRequest(new ErrorResponse { Errors = errors });

            r.Status = approve ? ContentRequestStatus.Approved : ContentRequestStatus.Rejected;
            r.ReviewedById = session.EmployeeId;
            r.ReviewedAt = DateTime.UtcNow;
            r.ReviewNote = string.IsNullOrWhiteSpace(review.ReviewNote) ? null : review.ReviewNote.Trim();
            r.UpdatedAt = DateTime.UtcNow;
            r.IsSynced = false;
            repo.Save();
            return NoContent();
        }

        // ---- who can see and change what ----

        // Admin uses the branch they picked; everyone else is tied to their own branch
        private static int? EffectiveBranch(UserSession session, int? requestedBranchId)
        {
            return session.Role == Role.Admin ? requestedBranchId : session.BranchId;
        }

        private static bool InScope(UserSession session, Customer? c)
        {
            return c != null && (session.Role == Role.Admin || c.BranchId == session.BranchId);
        }

        private static bool CanChange(UserSession session, ContentRequest r)
        {
            return session.Role == Role.Admin || r.RequestedById == session.EmployeeId;
        }

        // ---- checks and helpers ----

        private static List<Platform> WantedPlatforms(ContentRequest x)
        {
            return (x.Platforms ?? new List<ContentRequestPlatform>()).Select(p => p.Platform).Distinct().ToList();
        }

        private static List<string> Check(UserSession session, ContentRequestRepository repo, ContentRequest x)
        {
            var errors = ContentRequestRules.Validate(x, DateTime.Today);
            if (WantedPlatforms(x).Any(p => !Enum.IsDefined(typeof(Platform), p))) errors.Add("Select a valid platform.");
            if (errors.Count > 0) return errors;

            var customer = repo.FindCustomer(x.CustomerId);
            if (!InScope(session, customer))
                errors.Add("Select a valid customer.");
            else if (customer!.Status != CustomerStatus.Active)
                errors.Add("Only Active customers can have content requests.");
            return errors;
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

        // Fill in the names the screen shows, then drop the linked customer and employees so their private fields
        // (identity id, email and so on) never leave the server, and so the JSON has no loops.
        private static ContentRequest ForScreen(ContentRequest r)
        {
            r.CustomerName = r.Customer?.Name ?? "";
            r.RequestedByName = r.RequestedBy?.FullName ?? "";
            r.ReviewedByName = r.ReviewedBy?.FullName;

            r.Platforms = r.Platforms.OrderBy(p => p.Platform).ToList();
            foreach (var p in r.Platforms) p.ContentRequest = null;

            r.Customer = null;
            r.RequestedBy = null;
            r.ReviewedBy = null;
            return r;
        }
    }
}