using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MomentumCRM.api.services;
using MomentumCRM.domain.session;
using MomentumCRM.domain.entities;
using MomentumCRM.domain.enums;
using MomentumCRM.infrastructure.data;

namespace MomentumCRM.api.Controllers
{
    // Super Admin only: every agency's subscription. Renew, change plan, cancel.
    [ApiController]
    [Authorize(Roles = "SuperAdmin")]
    [Route("api/subscriptions")]
    public class SubscriptionsController : ControllerBase
    {
        private readonly MasterCrmDbContext _master;
        private readonly TenantDbContextFactory _tenants;

        public SubscriptionsController(MasterCrmDbContext master, TenantDbContextFactory tenants)
        {
            _master = master;
            _tenants = tenants;
        }

        // GET api/subscriptions
        [HttpGet]
        public async Task<ActionResult<List<CompanySubscription>>> List()
        {
            var rows = await _master.CompanySubscriptions
                .AsNoTracking()
                .Include(s => s.Company)
                .Include(s => s.Plan)
                .ToListAsync();

            DateTime today = DateTime.Today;

            // an agency's current period is its latest one
            var currentIds = rows
                .GroupBy(s => s.CompanyId)
                .Select(g => g.OrderByDescending(s => s.StartDate).ThenByDescending(s => s.CompanySubscriptionId).First().CompanySubscriptionId)
                .ToHashSet();

            return rows
                .OrderBy(s => s.Company?.CompanyName)
                .ThenByDescending(s => s.StartDate)
                .Select(s => new CompanySubscription
                {
                    CompanySubscriptionId = s.CompanySubscriptionId,
                    CompanyId = s.CompanyId,
                    SubscriptionPlanId = s.SubscriptionPlanId,
                    StartDate = s.StartDate,
                    EndDate = s.EndDate,
                    Status = s.Status,
                    AgencyName = s.Company?.CompanyName ?? "",
                    AgencyCode = s.Company?.CompanyCode ?? "",
                    PlanName = s.Plan?.Name ?? "",
                    MonthlyFee = s.Plan?.MonthlyFee ?? 0,
                    MaxUsers = s.Plan?.MaxUsers ?? 0,
                    MaxBranches = s.Plan?.MaxBranches ?? 0,
                    IsCurrent = currentIds.Contains(s.CompanySubscriptionId),
                    DaysLeft = (s.EndDate.Date - today).Days
                })
                .ToList();
        }

        // POST api/subscriptions/3/renew
        // Another year from the later of today and the current end date. Also brings an expired or cancelled one back.
        [HttpPost("{id}/renew")]
        public async Task<IActionResult> Renew(int id)
        {
            var (sub, problem) = await FindCurrentAsync(id);
            if (sub == null) return problem!;

            DateTime from = sub.EndDate.Date > DateTime.Today ? sub.EndDate.Date : DateTime.Today;
            sub.EndDate = from.AddYears(1);
            sub.Status = SubscriptionStatus.Active;
            await ApplyApprovedRequestsAsync(sub);
            await _master.SaveChangesAsync();
            return NoContent();
        }

        // PUT api/subscriptions/3/plan   body: { "subscriptionPlanId": 2 }
        // Moves the agency to another plan, but only if what it already uses fits the new plan.
        [HttpPut("{id}/plan")]
        public async Task<IActionResult> ChangePlan(int id, CompanySubscription request)
        {
            var (sub, problem) = await FindCurrentAsync(id);
            if (sub == null) return problem!;

            var plan = await _master.SubscriptionPlans
                .FirstOrDefaultAsync(p => p.SubscriptionPlanId == request.SubscriptionPlanId && p.IsActive && !p.IsArchived);
            if (plan == null) return Problems("Select an active plan.");

            var db = await _master.CompanyDatabases.AsNoTracking()
                .FirstOrDefaultAsync(d => d.CompanyId == sub.CompanyId && d.IsActive);
            if (db == null || sub.Company == null) return Problems("This agency has no database set up.");

            var errors = new List<string>();
            try
            {
                using var ctx = _tenants.Create(sub.Company.CompanyCode, db.ServerName, db.DatabaseName);
                int users = ctx.Employees.Count(e => e.IsActive);
                int branches = ctx.Branches.Count(b => b.IsActive);

                if (users > plan.MaxUsers)
                    errors.Add(sub.Company.CompanyName + " has " + users + " active users, but " + plan.Name + " allows " + plan.MaxUsers + ".");
                if (branches > plan.MaxBranches)
                    errors.Add(sub.Company.CompanyName + " has " + branches + " active branches, but " + plan.Name + " allows " + plan.MaxBranches + ".");
            }
            catch (Exception)
            {
                errors.Add("Could not check what the agency uses. Test its connection in Settings first.");
            }
            if (errors.Count > 0) return BadRequest(new { Errors = errors });

            sub.SubscriptionPlanId = plan.SubscriptionPlanId;
            await _master.SaveChangesAsync();
            return NoContent();
        }

        // POST api/subscriptions/3/cancel   (the agency can no longer log in until it is renewed)
        [HttpPost("{id}/cancel")]
        public async Task<IActionResult> Cancel(int id)
        {
            var (sub, problem) = await FindCurrentAsync(id);
            if (sub == null) return problem!;

            sub.Status = SubscriptionStatus.Cancelled;
            await _master.SaveChangesAsync();
            return NoContent();
        }

        // A renewal starts the next period, so what was approved for "the end of the period" happens now:
        // an approved downgrade is applied (if the agency still fits the smaller plan), an approved cancellation is dropped.
        private async Task ApplyApprovedRequestsAsync(CompanySubscription sub)
        {
            var open = await _master.SubscriptionRequests.Include(r => r.RequestedPlan)
                .Where(r => r.CompanyId == sub.CompanyId && r.Status == SubscriptionRequestStatus.Approved && r.AppliedAt == null)
                .ToListAsync();

            foreach (var r in open)
            {
                if (r.Type == SubscriptionRequestType.Downgrade && r.RequestedPlan != null && sub.Company != null
                    && r.RequestedPlan.IsActive && !r.RequestedPlan.IsArchived)
                {
                    var errors = await PlanFit.ProblemsAsync(_master, _tenants, sub.Company, r.RequestedPlan);
                    if (errors.Count == 0)
                    {
                        sub.SubscriptionPlanId = r.RequestedPlan.SubscriptionPlanId;
                        r.AppliedAt = DateTime.UtcNow;
                    }
                    else
                    {
                        r.Status = SubscriptionRequestStatus.Declined;
                        r.DecisionNote = "Not applied at renewal. " + string.Join(" ", errors);
                    }
                    continue;
                }

                r.Status = SubscriptionRequestStatus.Withdrawn;
                r.DecisionNote = r.Type == SubscriptionRequestType.Cancellation
                    ? "Renewed by the system administrator, so the cancellation did not go ahead."
                    : "Not applied at renewal.";
            }
        }

        // Only an agency's current (latest) period can be changed
        private async Task<(CompanySubscription? Sub, IActionResult? Problem)> FindCurrentAsync(int id)
        {
            var sub = await _master.CompanySubscriptions.Include(s => s.Company).FirstOrDefaultAsync(s => s.CompanySubscriptionId == id);
            if (sub == null) return (null, NotFound());

            var latest = await _master.CompanySubscriptions
                .Where(s => s.CompanyId == sub.CompanyId)
                .OrderByDescending(s => s.StartDate)
                .ThenByDescending(s => s.CompanySubscriptionId)
                .FirstOrDefaultAsync();

            if (latest == null || latest.CompanySubscriptionId != sub.CompanySubscriptionId)
                return (null, Problems("Only the agency's current subscription can be changed."));

            return (sub, null);
        }

        private IActionResult Problems(string message)
        {
            return BadRequest(new { Errors = new List<string> { message } });
        }
    }
}