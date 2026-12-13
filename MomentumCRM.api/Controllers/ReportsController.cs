using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MomentumCRM.api.services;
using MomentumCRM.domain.dtos;
using MomentumCRM.domain.entities;
using MomentumCRM.domain.enums;
using MomentumCRM.infrastructure.data;
using MomentumCRM.infrastructure.repositories;

namespace MomentumCRM.api.Controllers
{
    // Admin and Manager, and only on a plan with Business Intelligence.
    // Each report is a list of entities for the period; the screen turns it into the table and the PDF.
    // Admin can pick a branch (or all); a Manager only ever gets their own branch.
    [ApiController]
    [Authorize]
    [Route("api/reports")]
    public class ReportsController : ControllerBase
    {
        private readonly TenantDbContextFactory _tenants;
        private readonly MasterCrmDbContext _master;

        public ReportsController(TenantDbContextFactory tenants, MasterCrmDbContext master)
        {
            _tenants = tenants;
            _master = master;
        }

        // Who may ask, whether the plan includes Business Intelligence, and whether the period makes sense. Null = fine.
        private ActionResult? Gate(UserSession session, DateTime from, DateTime to, bool dated)
        {
            if (session.Role != Role.Admin && session.Role != Role.Manager) return Forbid();
            if (!PlanFeatures.For(_master, session.CompanyId).BusinessIntelligence)
                return StatusCode(403, new ErrorResponse { Errors = new List<string> { "Business Intelligence isn't included in your plan." } });

            if (dated)
            {
                if (to.Date < from.Date)
                    return BadRequest(new ErrorResponse { Errors = new List<string> { "The end date can't be before the start date." } });
                if ((to.Date - from.Date).Days > 400)
                    return BadRequest(new ErrorResponse { Errors = new List<string> { "Choose a period of 400 days or less." } });
            }
            return null;
        }

        private static int? BranchFor(UserSession session, int? requested)
        {
            return session.Role == Role.Admin ? requested : session.BranchId;
        }

        private static bool InRange(DateTime date, DateTime from, DateTime to)
        {
            return date.Date >= from.Date && date.Date <= to.Date;
        }

        // Times are saved in UTC; reports filter by local dates
        private static DateTime Local(DateTime utc)
        {
            return DateTime.SpecifyKind(utc, DateTimeKind.Utc).ToLocalTime();
        }

        // GET api/reports/payments?from=2026-11-01&to=2026-11-30&branchId=2   (by the date they were paid)
        [HttpGet("payments")]
        public ActionResult<List<Payment>> Payments(DateTime from, DateTime to, int? branchId)
        {
            var session = TokenService.ReadSession(User);
            var blocked = Gate(session, from, to, true);
            if (blocked != null) return blocked;

            using var ctx = _tenants.Create(session.CompanyCode, session.ServerName, session.DatabaseName);
            var rows = new PaymentRepository(ctx).GetPayments(BranchFor(session, branchId))
                .Where(p => InRange(p.PaidDate, from, to))
                .OrderBy(p => p.PaidDate)
                .ToList();

            foreach (var p in rows)
            {
                p.CustomerName = p.Retainer?.Customer?.Name;
                p.TierName = p.Retainer?.Tier?.Name;
                p.RecordedByName = p.RecordedBy?.FullName;
                p.VoidedByName = p.VoidedBy?.FullName;
                p.Retainer = null;
                p.RecordedBy = null;
                p.VoidedBy = null;
                p.VoidRequestedBy = null;
            }
            return rows;
        }

        // GET api/reports/interactions   (inquiries, complaints and feedback, by the date they were logged)
        [HttpGet("interactions")]
        public ActionResult<List<CustomerInteraction>> Interactions(DateTime from, DateTime to, int? branchId)
        {
            var session = TokenService.ReadSession(User);
            var blocked = Gate(session, from, to, true);
            if (blocked != null) return blocked;

            using var ctx = _tenants.Create(session.CompanyCode, session.ServerName, session.DatabaseName);
            var repo = new InteractionRepository(ctx);
            int? branch = BranchFor(session, branchId);

            var rows = new List<CustomerInteraction>();
            foreach (InteractionKind kind in Enum.GetValues<InteractionKind>())
                rows.AddRange(repo.GetAll(kind, branch));

            rows = rows.Where(i => InRange(Local(i.DateLogged), from, to)).OrderBy(i => i.DateLogged).ToList();
            foreach (var i in rows)
            {
                i.CustomerName = i.Customer?.Name;
                i.LoggedByName = i.LoggedBy?.FullName;
                i.ResolvedByName = i.ResolvedBy?.FullName;
                i.Customer = null;
                i.LoggedBy = null;
                i.ResolvedBy = null;
            }
            return rows;
        }

        // GET api/reports/production   (by the date the deliverable was created)
        [HttpGet("production")]
        public ActionResult<List<Deliverable>> Production(DateTime from, DateTime to, int? branchId)
        {
            var session = TokenService.ReadSession(User);
            var blocked = Gate(session, from, to, true);
            if (blocked != null) return blocked;

            using var ctx = _tenants.Create(session.CompanyCode, session.ServerName, session.DatabaseName);
            var rows = new ProductionRepository(ctx).GetAll(BranchFor(session, branchId), null)
                .Where(d => InRange(Local(d.CreatedAt), from, to))
                .OrderBy(d => d.CreatedAt)
                .ToList();

            foreach (var d in rows)
            {
                d.CustomerName = d.ContentRequest?.Customer?.Name;
                d.VideographerName = d.Videographer?.FullName;
                d.EditorName = d.Editor?.FullName;
                d.SocialMediaManagerName = d.SocialMediaManager?.FullName;
                d.ContentRequest = null;
                d.Videographer = null;
                d.Editor = null;
                d.SocialMediaManager = null;
                foreach (var p in d.Platforms) p.Deliverable = null;
            }
            return rows;
        }

        // GET api/reports/contracts   (Active contracts ending in the period)
        [HttpGet("contracts")]
        public ActionResult<List<Contract>> Contracts(DateTime from, DateTime to, int? branchId)
        {
            var session = TokenService.ReadSession(User);
            var blocked = Gate(session, from, to, true);
            if (blocked != null) return blocked;

            using var ctx = _tenants.Create(session.CompanyCode, session.ServerName, session.DatabaseName);
            var rows = new AgreementRepository(ctx).GetContracts(BranchFor(session, branchId))
                .Where(c => c.Status == ContractStatus.Active && InRange(c.ExpiryDate, from, to))
                .OrderBy(c => c.ExpiryDate)
                .ToList();

            foreach (var c in rows)
            {
                c.CustomerName = c.Customer?.Name;
                c.Customer = null;
            }
            return rows;
        }

        // GET api/reports/requests   (content requests, by the date they were made)
        [HttpGet("requests")]
        public ActionResult<List<ContentRequest>> Requests(DateTime from, DateTime to, int? branchId)
        {
            var session = TokenService.ReadSession(User);
            var blocked = Gate(session, from, to, true);
            if (blocked != null) return blocked;

            using var ctx = _tenants.Create(session.CompanyCode, session.ServerName, session.DatabaseName);
            var rows = new ContentRequestRepository(ctx).GetAll(BranchFor(session, branchId))
                .Where(r => InRange(Local(r.CreatedAt), from, to))
                .OrderBy(r => r.CreatedAt)
                .ToList();

            foreach (var r in rows)
            {
                r.CustomerName = r.Customer?.Name;
                r.RequestedByName = r.RequestedBy?.FullName;
                r.ReviewedByName = r.ReviewedBy?.FullName;
                r.Customer = null;
                r.RequestedBy = null;
                r.ReviewedBy = null;
                if (r.Platforms != null)
                    foreach (var p in r.Platforms) p.ContentRequest = null;
            }
            return rows;
        }

        // GET api/reports/customers   (every customer; the Dashboard's "Customers by status" table, no dates)
        [HttpGet("customers")]
        public ActionResult<List<Customer>> Customers(int? branchId)
        {
            var session = TokenService.ReadSession(User);
            var blocked = Gate(session, DateTime.Today, DateTime.Today, false);
            if (blocked != null) return blocked;

            using var ctx = _tenants.Create(session.CompanyCode, session.ServerName, session.DatabaseName);
            int? branch = BranchFor(session, branchId);

            var query = ctx.Customers.AsNoTracking().Include(c => c.Branch).Include(c => c.Manager).AsQueryable();
            if (branch != null) query = query.Where(c => c.BranchId == branch);

            var rows = query.OrderBy(c => c.Status).ThenBy(c => c.Name).ToList();
            foreach (var c in rows)
            {
                c.BranchName = c.Branch?.Name;
                c.ManagerName = c.Manager?.FullName;
                c.Branch = null;
                c.Manager = null;
            }
            return rows;
        }
    }
}