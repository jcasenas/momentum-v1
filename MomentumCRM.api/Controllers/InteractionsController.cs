using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MomentumCRM.api.services;
using MomentumCRM.domain.dtos;
using MomentumCRM.domain.entities;
using MomentumCRM.domain.enums;
using MomentumCRM.domain.rules;
using MomentumCRM.infrastructure.data;
using MomentumCRM.infrastructure.repositories;

namespace MomentumCRM.api.Controllers
{
    // {kind} in the route is Inquiry, Complaint or Feedback. The logic lives here, over the repository.
    // Every action opens the database of the tenant named in the login token.
    // Records are archived, never deleted. Staff only see and change the records they logged.
    [ApiController]
    [Authorize]
    [Route("api/interactions")]
    public class InteractionsController : ControllerBase
    {
        private readonly TenantDbContextFactory _tenants;

        public InteractionsController(TenantDbContextFactory tenants)
        {
            _tenants = tenants;
        }

        // Admin can look at any branch (or all). Managers and Staff only ever see their own branch.
        private static int? EffectiveBranch(UserSession session, int? requestedBranchId)
        {
            return session.Role == Role.Admin ? requestedBranchId : session.BranchId;
        }

        // Staff can only change records they logged themselves. Managers and Admins can change any.
        private static bool CanModify(UserSession session, CustomerInteraction x)
        {
            return session.Role != Role.Staff || x.LoggedById == session.EmployeeId;
        }

        // GET api/interactions/Complaint?branchId=2&archived=false
        [HttpGet("{kind}")]
        public ActionResult<List<CustomerInteraction>> List(InteractionKind kind, int? branchId, bool archived = false)
        {
            var session = TokenService.ReadSession(User);
            using var ctx = _tenants.Create(session.CompanyCode, session.ServerName, session.DatabaseName);
            var repo = new InteractionRepository(ctx);

            var list = repo.GetAll(kind, EffectiveBranch(session, branchId), archived);

            // Staff only see the records they logged themselves
            if (session.Role == Role.Staff)
                list = list.Where(i => i.LoggedById == session.EmployeeId).ToList();

            return list.Select(ForScreen).ToList();
        }

        // GET api/interactions/Complaint/customers   (for the customer dropdown: only CustomerId and Name are filled)
        // Feedback and complaints come from customers only, so Prospects are left out for them.
        [HttpGet("{kind}/customers")]
        public ActionResult<List<Customer>> Customers(InteractionKind kind)
        {
            var session = TokenService.ReadSession(User);
            using var ctx = _tenants.Create(session.CompanyCode, session.ServerName, session.DatabaseName);

            IQueryable<Customer> query = ctx.Customers.AsNoTracking().Where(c => !c.IsArchived);
            if (kind != InteractionKind.Inquiry)
                query = query.Where(c => c.Status != CustomerStatus.Prospect);

            int? branch = EffectiveBranch(session, null);
            if (branch != null)
                query = query.Where(c => c.BranchId == branch);

            return query
                .OrderBy(c => c.Name)
                .Select(c => new Customer { CustomerId = c.CustomerId, Name = c.Name })
                .ToList();
        }

        // POST api/interactions/Complaint   (returns the new id)
        [HttpPost("{kind}")]
        public ActionResult<int> Add(InteractionKind kind, CustomerInteraction request)
        {
            var errors = InteractionRules.Validate(kind, request);
            if (errors.Count > 0) return BadRequest(new ErrorResponse { Errors = errors });

            var session = TokenService.ReadSession(User);
            using var ctx = _tenants.Create(session.CompanyCode, session.ServerName, session.DatabaseName);
            var repo = new InteractionRepository(ctx);

            var x = new CustomerInteraction
            {
                CustomerId = request.CustomerId,
                Type = kind.ToType(),
                Sentiment = kind.ToSentiment(),
                Rating = request.Rating,
                Subject = request.Subject.Trim(),
                Details = request.Details,
                Status = request.Status,
                ResolutionNote = request.ResolutionNote,
                LoggedById = session.EmployeeId      // from the token, never from the screen
            };
            ApplyResolution(session, x);
            return repo.Add(x);
        }

        // PUT api/interactions/Complaint/12   (Staff: only their own records)
        [HttpPut("{kind}/{id}")]
        public IActionResult Update(InteractionKind kind, int id, CustomerInteraction request)
        {
            var errors = InteractionRules.Validate(kind, request);
            if (errors.Count > 0) return BadRequest(new ErrorResponse { Errors = errors });

            var session = TokenService.ReadSession(User);
            using var ctx = _tenants.Create(session.CompanyCode, session.ServerName, session.DatabaseName);
            var repo = new InteractionRepository(ctx);

            var x = repo.Find(id);
            if (x == null) return NotFound();
            if (!CanModify(session, x)) return Forbid();

            x.CustomerId = request.CustomerId;
            x.Rating = request.Rating;
            x.Subject = request.Subject.Trim();
            x.Details = request.Details;
            x.Status = request.Status;
            x.ResolutionNote = request.ResolutionNote;
            ApplyResolution(session, x);

            x.UpdatedAt = DateTime.UtcNow;
            x.IsSynced = false;
            repo.Save();
            return NoContent();
        }

        // PUT api/interactions/Complaint/12/archive?archived=true   (archived=false restores it)
        [HttpPut("{kind}/{id}/archive")]
        public IActionResult Archive(InteractionKind kind, int id, bool archived = true)
        {
            var session = TokenService.ReadSession(User);
            using var ctx = _tenants.Create(session.CompanyCode, session.ServerName, session.DatabaseName);
            var repo = new InteractionRepository(ctx);

            var x = repo.Find(id);
            if (x == null) return NotFound();
            if (!CanModify(session, x)) return Forbid();

            x.IsArchived = archived;
            x.UpdatedAt = DateTime.UtcNow;
            x.IsSynced = false;
            repo.Save();
            return NoContent();
        }

        // =============== helpers ===============
        // Resolved records remember who closed them and when; anything else clears it
        private static void ApplyResolution(UserSession session, CustomerInteraction x)
        {
            if (x.Status == InteractionStatus.Resolved)
            {
                x.ResolvedById ??= session.EmployeeId;
                x.ResolvedAt ??= DateTime.UtcNow;
            }
            else
            {
                x.ResolvedById = null;
                x.ResolvedAt = null;
                x.ResolutionNote = null;
            }
        }

        // Fills in the names for the screen and removes the navigation properties, so nothing private leaves the server
        private static CustomerInteraction ForScreen(CustomerInteraction x)
        {
            x.CustomerName = x.Customer?.Name ?? "";
            x.LoggedByName = x.LoggedBy?.FullName ?? "";
            x.ResolvedByName = x.ResolvedBy?.FullName;
            x.Customer = null;
            x.LoggedBy = null;
            x.ResolvedBy = null;
            return x;
        }
    }
}