using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MomentumCRM.api.services;
using MomentumCRM.domain.session;
using MomentumCRM.domain.entities;
using MomentumCRM.domain.enums;
using MomentumCRM.domain.rules;
using MomentumCRM.infrastructure.data;
using MomentumCRM.infrastructure.repositories;

namespace MomentumCRM.api.Controllers
{
    // Admin and Manager, and only on a plan with Business Intelligence.
    // Each report is a list of entities for the period; the screen turns it into the table and the PDF.
    // Admin can pick a branch (or all); a Manager only ever gets the customers they handle (inside their own branch).
    // Every PDF a user saves is added to the export history (ReportExports). An Admin sees everyone's, a Manager only their own.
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
                return StatusCode(403, new { Errors = new List<string> { "Business Intelligence isn't included in your plan." } });

            if (dated)
            {
                if (to.Date < from.Date)
                    return BadRequest(new { Errors = new List<string> { "The end date can't be before the start date." } });
                if ((to.Date - from.Date).Days > 400)
                    return BadRequest(new { Errors = new List<string> { "Choose a period of 400 days or less." } });
            }
            return null;
        }

        private static int? BranchFor(UserSession session, int? requested)
        {
            return session.Role == Role.Admin ? requested : session.BranchId;
        }

        // A Manager's reports only cover the customers they handle. Null for the Admin (no limit).
        private static HashSet<int>? MyCustomers(TenantCrmDbContext ctx, UserSession session)
        {
            if (session.Role != Role.Manager) return null;
            return ctx.Customers.AsNoTracking()
                .Where(c => c.ManagerId == session.EmployeeId)
                .Select(c => c.CustomerId)
                .ToHashSet();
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

            var mine = MyCustomers(ctx, session);
            if (mine != null) rows = rows.Where(p => p.Retainer != null && mine.Contains(p.Retainer.CustomerId)).ToList();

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

            var mine = MyCustomers(ctx, session);
            if (mine != null) rows = rows.Where(i => mine.Contains(i.CustomerId)).ToList();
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

            var mine = MyCustomers(ctx, session);
            if (mine != null) rows = rows.Where(d => d.ContentRequest != null && mine.Contains(d.ContentRequest.CustomerId)).ToList();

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

            var mine = MyCustomers(ctx, session);
            if (mine != null) rows = rows.Where(c => mine.Contains(c.CustomerId)).ToList();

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

            var mine = MyCustomers(ctx, session);
            if (mine != null) rows = rows.Where(r => mine.Contains(r.CustomerId)).ToList();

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

        // GET api/reports/retention   (the customer actions history: promotions offered or removed and the emails about them, by the date they were done)
        [HttpGet("retention")]
        public ActionResult<List<RetentionAction>> Retention(DateTime from, DateTime to, int? branchId)
        {
            var session = TokenService.ReadSession(User);
            var blocked = Gate(session, from, to, true);
            if (blocked != null) return blocked;

            using var ctx = _tenants.Create(session.CompanyCode, session.ServerName, session.DatabaseName);
            int? branch = BranchFor(session, branchId);

            var query = ctx.RetentionActions.AsNoTracking().Include(a => a.Customer).Include(a => a.PerformedBy).AsQueryable();
            if (branch != null) query = query.Where(a => a.Customer != null && a.Customer.BranchId == branch);

            var rows = query.OrderBy(a => a.PerformedAt).ToList()
                .Where(a => InRange(Local(a.PerformedAt), from, to))
                .ToList();

            var mine = MyCustomers(ctx, session);
            if (mine != null) rows = rows.Where(a => mine.Contains(a.CustomerId)).ToList();

            foreach (var a in rows)
            {
                a.CustomerName = a.Customer?.Name;
                a.PerformedByName = a.PerformedBy?.FullName;
                a.Customer = null;
                a.PerformedBy = null;
            }
            return rows;
        }

        // GET api/reports/retainers?branchId=2   (the current retainers with their tier and promotion; the Contracts report joins them to the contracts)
        [HttpGet("retainers")]
        public ActionResult<List<Retainer>> Retainers(int? branchId)
        {
            var session = TokenService.ReadSession(User);
            var blocked = Gate(session, DateTime.Today, DateTime.Today, false);
            if (blocked != null) return blocked;

            using var ctx = _tenants.Create(session.CompanyCode, session.ServerName, session.DatabaseName);
            int? branch = BranchFor(session, branchId);

            var query = ctx.Retainers.AsNoTracking()
                .Include(r => r.Customer).Include(r => r.Tier).Include(r => r.Promotion)
                .Where(r => !r.IsArchived && (r.Status == RetainerStatus.Active || r.Status == RetainerStatus.Paused))
                .AsQueryable();
            if (branch != null) query = query.Where(r => r.Customer != null && r.Customer.BranchId == branch);

            var rows = query.ToList();
            var mine = MyCustomers(ctx, session);
            if (mine != null) rows = rows.Where(r => mine.Contains(r.CustomerId)).ToList();

            foreach (var r in rows)
            {
                r.CustomerName = r.Customer?.Name;
                r.Customer = null;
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
            if (session.Role == Role.Manager) query = query.Where(c => c.ManagerId == session.EmployeeId);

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

        // POST api/reports/exports   (the screen calls this after it saved a PDF; returns the new history id)
        [HttpPost("exports")]
        public ActionResult<int> LogExport(ReportExport x)
        {
            var session = TokenService.ReadSession(User);
            var blocked = Gate(session, DateTime.Today, DateTime.Today, false);
            if (blocked != null) return blocked;

            var errors = ReportExportRules.Validate(x);
            if (errors.Count > 0) return BadRequest(new { Errors = errors });

            using var ctx = _tenants.Create(session.CompanyCode, session.ServerName, session.DatabaseName);
            return new ReportExportRepository(ctx).Add(new ReportExport
            {
                Kind = x.Kind.Trim().ToLowerInvariant(),
                Title = x.Title.Trim(),
                DateFrom = x.DateFrom?.Date,
                DateTo = x.DateTo?.Date,
                BranchId = BranchFor(session, x.BranchId),
                RowCount = x.RowCount,
                FileName = Path.GetFileName(x.FileName.Trim()),
                FilePath = string.IsNullOrWhiteSpace(x.FilePath) ? null : x.FilePath.Trim(),
                ExportedById = session.EmployeeId,
                ExportedAt = DateTime.UtcNow
            });
        }

        // GET api/reports/exports?take=100   (newest first; the Admin sees everyone's, a Manager only their own)
        [HttpGet("exports")]
        public ActionResult<List<ReportExport>> Exports(int take = 100)
        {
            var session = TokenService.ReadSession(User);
            var blocked = Gate(session, DateTime.Today, DateTime.Today, false);
            if (blocked != null) return blocked;

            using var ctx = _tenants.Create(session.CompanyCode, session.ServerName, session.DatabaseName);
            var rows = new ReportExportRepository(ctx).GetRecent(session.Role == Role.Manager ? session.EmployeeId : (int?)null, Math.Clamp(take, 1, 500));

            foreach (var e in rows)
            {
                e.ExportedByName = e.ExportedBy?.FullName;
                e.ExportedBy = null;
            }
            return rows;
        }
    }
}