using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using MomentumCRM.api.services;
using MomentumCRM.domain.session;
using MomentumCRM.domain.entities;
using MomentumCRM.domain.enums;
using MomentumCRM.infrastructure.data;
using MomentumCRM.infrastructure.repositories;

namespace MomentumCRM.api.Controllers
{
    // Admin and Manager. The Dashboard is made of plain entity lists; the screen counts them.
    // Admin can look at one branch or all (branchId); a Manager always gets their own branch.
    // Without Business Intelligence the agency keeps the number cards and the two lists, so the
    // chart lists (deliverables, payments, retainers) come back empty from here, not just hidden on the screen.
    [ApiController]
    [Authorize]
    [Route("api/dashboard")]
    public class DashboardController : ControllerBase
    {
        private readonly TenantDbContextFactory _tenants;
        private readonly MasterCrmDbContext _master;

        public DashboardController(TenantDbContextFactory tenants, MasterCrmDbContext master)
        {
            _tenants = tenants;
            _master = master;
        }

        private static int? BranchFor(UserSession session, int? requested)
        {
            return session.Role == Role.Admin ? requested : session.BranchId;
        }

        private static bool Allowed(UserSession session)
        {
            return session.Role == Role.Admin || session.Role == Role.Manager;
        }

        // GET api/dashboard/customers?branchId=2   (Active count, new this quarter, customers by status)
        [HttpGet("customers")]
        public ActionResult<List<Customer>> Customers(int? branchId = null)
        {
            var session = TokenService.ReadSession(User);
            if (!Allowed(session)) return Forbid();

            using var ctx = _tenants.Create(session.CompanyCode, session.ServerName, session.DatabaseName);
            return new DashboardRepository(ctx).Customers(BranchFor(session, branchId));
        }

        // GET api/dashboard/requests   (Pending requests)
        [HttpGet("requests")]
        public ActionResult<List<ContentRequest>> Requests(int? branchId = null)
        {
            var session = TokenService.ReadSession(User);
            if (!Allowed(session)) return Forbid();

            using var ctx = _tenants.Create(session.CompanyCode, session.ServerName, session.DatabaseName);
            return new DashboardRepository(ctx).PendingRequests(BranchFor(session, branchId));
        }

        // GET api/dashboard/interactions   (not Resolved yet)
        [HttpGet("interactions")]
        public ActionResult<List<CustomerInteraction>> Interactions(int? branchId = null)
        {
            var session = TokenService.ReadSession(User);
            if (!Allowed(session)) return Forbid();

            using var ctx = _tenants.Create(session.CompanyCode, session.ServerName, session.DatabaseName);
            return new DashboardRepository(ctx).OpenInteractions(BranchFor(session, branchId));
        }

        // GET api/dashboard/contracts   (Active contracts ending within 30 days, soonest first)
        [HttpGet("contracts")]
        public ActionResult<List<Contract>> Contracts(int? branchId = null)
        {
            var session = TokenService.ReadSession(User);
            if (!Allowed(session)) return Forbid();

            using var ctx = _tenants.Create(session.CompanyCode, session.ServerName, session.DatabaseName);
            DateTime today = DateTime.Today;
            var list = new DashboardRepository(ctx).ExpiringContracts(today, today.AddDays(30), BranchFor(session, branchId));
            foreach (var c in list)
            {
                c.CustomerName = c.Customer?.Name;
                c.Customer = null;
            }
            return list;
        }

        // GET api/dashboard/deliverables   (output, platforms and workflow charts; Business Intelligence)
        [HttpGet("deliverables")]
        public ActionResult<List<Deliverable>> Deliverables(int? branchId = null)
        {
            var session = TokenService.ReadSession(User);
            if (!Allowed(session)) return Forbid();
            if (!HasBusinessIntelligence(session)) return new List<Deliverable>();

            using var ctx = _tenants.Create(session.CompanyCode, session.ServerName, session.DatabaseName);
            var list = new DashboardRepository(ctx).Deliverables(BranchFor(session, branchId));
            foreach (var d in list)
                foreach (var p in d.Platforms) p.Deliverable = null;
            return list;
        }

        // GET api/dashboard/payments?from=2026-09-01   (Paid payments from that month, and always at least the last six months; Business Intelligence)
        [HttpGet("payments")]
        public ActionResult<List<Payment>> Payments(int? branchId = null, DateTime? from = null)
        {
            var session = TokenService.ReadSession(User);
            if (!Allowed(session)) return Forbid();
            if (!HasBusinessIntelligence(session)) return new List<Payment>();

            using var ctx = _tenants.Create(session.CompanyCode, session.ServerName, session.DatabaseName);
            var sixMonthsAgo = new DateTime(DateTime.Today.Year, DateTime.Today.Month, 1).AddMonths(-5);
            var firstMonth = from.HasValue ? new DateTime(from.Value.Year, from.Value.Month, 1) : sixMonthsAgo;
            if (firstMonth > sixMonthsAgo) firstMonth = sixMonthsAgo;   // Open Retention reads each customer's last paid month from the same list
            return new DashboardRepository(ctx).PaidPayments(firstMonth, BranchFor(session, branchId));
        }

        // GET api/dashboard/retainers   (Active retainers with their fee and discount, for the monthly target; Business Intelligence)
        [HttpGet("retainers")]
        public ActionResult<List<Retainer>> Retainers(int? branchId = null)
        {
            var session = TokenService.ReadSession(User);
            if (!Allowed(session)) return Forbid();
            if (!HasBusinessIntelligence(session)) return new List<Retainer>();

            using var ctx = _tenants.Create(session.CompanyCode, session.ServerName, session.DatabaseName);
            var list = new DashboardRepository(ctx).ActiveRetainers(BranchFor(session, branchId));
            foreach (var r in list)
            {
                r.TierName = r.Tier?.Name;
                r.MonthlyFee = r.Tier?.MonthlyFee ?? 0;
                r.PromotionName = r.Promotion?.Name;
                r.PercentOff = r.Promotion?.PercentOff ?? 0;
                r.Tier = null;
                r.Promotion = null;
            }
            return list;
        }

        private bool HasBusinessIntelligence(UserSession session)
        {
            return PlanFeatures.For(_master, session.CompanyId).BusinessIntelligence;
        }
    }
}