using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MomentumCRM.api.services;
using MomentumCRM.domain.entities;
using MomentumCRM.domain.enums;
using MomentumCRM.infrastructure.data;
using MomentumCRM.infrastructure.repositories;

namespace MomentumCRM.api.Controllers
{
    // The Admin's view of the agency's plan. Only the system administrator changes plans.
    [ApiController]
    [Authorize]
    [Route("api/subscription")]
    public class SubscriptionController : ControllerBase
    {
        private readonly MasterCrmDbContext _master;
        private readonly TenantDbContextFactory _tenants;

        public SubscriptionController(MasterCrmDbContext master, TenantDbContextFactory tenants)
        {
            _master = master;
            _tenants = tenants;
        }

        // GET api/subscription   (the agency's periods, newest first. The first one is the current plan, with what it uses.)
        [HttpGet]
        public ActionResult<List<CompanySubscription>> Get()
        {
            var session = TokenService.ReadSession(User);
            if (session.Role != Role.Admin) return Forbid();

            var subscriptions = _master.CompanySubscriptions
                .AsNoTracking()
                .Include(s => s.Plan)
                .Where(s => s.CompanyId == session.CompanyId)
                .OrderByDescending(s => s.StartDate)
                .ToList();

            int users = 0;
            int branches = 0;
            if (subscriptions.Count > 0)
            {
                using var ctx = _tenants.Create(session.CompanyCode, session.ServerName, session.DatabaseName);
                users = new EmployeeRepository(ctx).CountActive();
                branches = ctx.Branches.Count(b => b.IsActive);
            }

            var list = new List<CompanySubscription>();
            for (int i = 0; i < subscriptions.Count; i++)
            {
                var s = subscriptions[i];
                list.Add(new CompanySubscription
                {
                    CompanySubscriptionId = s.CompanySubscriptionId,
                    CompanyId = s.CompanyId,
                    SubscriptionPlanId = s.SubscriptionPlanId,
                    StartDate = s.StartDate,
                    EndDate = s.EndDate,
                    Status = s.Status,
                    PlanName = s.Plan?.Name ?? "",
                    MonthlyFee = s.Plan?.MonthlyFee ?? 0,
                    MaxUsers = s.Plan?.MaxUsers ?? 0,
                    MaxBranches = s.Plan?.MaxBranches ?? 0,
                    IsCurrent = i == 0,
                    DaysLeft = (s.EndDate.Date - DateTime.Today).Days,
                    UsersUsed = i == 0 ? users : 0,
                    BranchesUsed = i == 0 ? branches : 0
                });
            }
            return list;
        }
    }
}