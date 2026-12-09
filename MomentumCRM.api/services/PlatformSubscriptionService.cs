using Microsoft.EntityFrameworkCore;
using MomentumCRM.domain.dtos;
using MomentumCRM.domain.entities;
using MomentumCRM.domain.enums;
using MomentumCRM.infrastructure.data;

namespace MomentumCRM.api.services
{
    // The Super Admin's control over every agency's subscription: renew, change plan, cancel
    public class PlatformSubscriptionService
    {
        private readonly MasterCrmDbContext _master;
        private readonly TenantDbContextFactory _tenants;

        public PlatformSubscriptionService(MasterCrmDbContext master, TenantDbContextFactory tenants)
        {
            _master = master;
            _tenants = tenants;
        }

        public async Task<List<PlatformSubscriptionDto>> ListAsync()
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
                .Select(s => new PlatformSubscriptionDto
                {
                    SubscriptionId = s.CompanySubscriptionId,
                    CompanyId = s.CompanyId,
                    AgencyName = s.Company?.CompanyName ?? "",
                    AgencyCode = s.Company?.CompanyCode ?? "",
                    PlanId = s.SubscriptionPlanId,
                    PlanName = s.Plan?.Name ?? "",
                    MonthlyFee = s.Plan?.MonthlyFee ?? 0,
                    MaxUsers = s.Plan?.MaxUsers ?? 0,
                    MaxBranches = s.Plan?.MaxBranches ?? 0,
                    StartDate = s.StartDate,
                    EndDate = s.EndDate,
                    Status = s.Status.ToString(),
                    IsCurrent = currentIds.Contains(s.CompanySubscriptionId),
                    DaysLeft = (s.EndDate.Date - today).Days
                })
                .ToList();
        }

        // Another year from the later of today and the current end date. Also brings an expired or cancelled one back.
        public async Task<bool> RenewAsync(int subscriptionId, List<string> errors)
        {
            var sub = await FindCurrentAsync(subscriptionId, errors);
            if (sub == null) return errors.Count > 0;

            DateTime from = sub.EndDate.Date > DateTime.Today ? sub.EndDate.Date : DateTime.Today;
            sub.EndDate = from.AddYears(1);
            sub.Status = SubscriptionStatus.Active;
            await _master.SaveChangesAsync();
            return true;
        }

        // Moves the agency to another plan, but only if what it already uses fits the new plan
        public async Task<bool> ChangePlanAsync(int subscriptionId, int planId, List<string> errors)
        {
            var sub = await FindCurrentAsync(subscriptionId, errors);
            if (sub == null) return errors.Count > 0;

            var plan = await _master.SubscriptionPlans.FirstOrDefaultAsync(p => p.SubscriptionPlanId == planId && p.IsActive && !p.IsArchived);
            if (plan == null)
            {
                errors.Add("Select an active plan.");
                return true;
            }

            var db = await _master.CompanyDatabases.AsNoTracking()
                .FirstOrDefaultAsync(d => d.CompanyId == sub.CompanyId && d.IsActive);
            if (db == null || sub.Company == null)
            {
                errors.Add("This agency has no database set up.");
                return true;
            }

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
            if (errors.Count > 0) return true;

            sub.SubscriptionPlanId = plan.SubscriptionPlanId;
            await _master.SaveChangesAsync();
            return true;
        }

        // The agency can no longer log in until it is renewed
        public async Task<bool> CancelAsync(int subscriptionId, List<string> errors)
        {
            var sub = await FindCurrentAsync(subscriptionId, errors);
            if (sub == null) return errors.Count > 0;

            sub.Status = SubscriptionStatus.Cancelled;
            await _master.SaveChangesAsync();
            return true;
        }

        // null with no errors = not found; null with errors = not the current period
        private async Task<CompanySubscription?> FindCurrentAsync(int subscriptionId, List<string> errors)
        {
            var sub = await _master.CompanySubscriptions.Include(s => s.Company).FirstOrDefaultAsync(s => s.CompanySubscriptionId == subscriptionId);
            if (sub == null) return null;

            var latest = await _master.CompanySubscriptions
                .Where(s => s.CompanyId == sub.CompanyId)
                .OrderByDescending(s => s.StartDate)
                .ThenByDescending(s => s.CompanySubscriptionId)
                .FirstOrDefaultAsync();

            if (latest == null || latest.CompanySubscriptionId != sub.CompanySubscriptionId)
            {
                errors.Add("Only the agency's current subscription can be changed.");
                return null;
            }
            return sub;
        }
    }
}