using Microsoft.EntityFrameworkCore;
using MomentumCRM.domain.entities;
using MomentumCRM.domain.enums;
using MomentumCRM.infrastructure.data;

namespace MomentumCRM.api.services
{
    // Does what an agency already uses fit a plan? Used for downgrades (request, approval and renewal).
    public static class PlanFit
    {
        public static List<string> Problems(TenantCrmDbContext ctx, string who, SubscriptionPlan plan)
        {
            var errors = new List<string>();
            int users = ctx.Employees.Count(e => e.IsActive);
            int branches = ctx.Branches.Count(b => b.IsActive);

            if (users > plan.MaxUsers)
                errors.Add(who + " has " + users + " active users, but " + plan.Name + " allows " + plan.MaxUsers + ". Archive or deactivate some users first.");
            if (branches > plan.MaxBranches)
                errors.Add(who + " has " + branches + " active branches, but " + plan.Name + " allows " + plan.MaxBranches + ". Archive some branches first.");
            return errors;
        }

        // Same check from Master, for the Super Admin side (opens the agency's own database)
        public static async Task<List<string>> ProblemsAsync(MasterCrmDbContext master, TenantDbContextFactory tenants, Company company, SubscriptionPlan plan)
        {
            var db = await master.CompanyDatabases.AsNoTracking()
                .FirstOrDefaultAsync(d => d.CompanyId == company.CompanyId && d.IsActive);
            if (db == null) return new List<string> { "This agency has no database set up." };

            try
            {
                using var ctx = tenants.Create(company.CompanyCode, db.ServerName, db.DatabaseName);
                return Problems(ctx, company.CompanyName, plan);
            }
            catch (Exception)
            {
                return new List<string> { "Could not check what the agency uses. Test its connection in Settings first." };
            }
        }

        // A dearer plan is an upgrade. At the same fee, the one that gives more is.
        public static SubscriptionRequestType Kind(SubscriptionPlan current, SubscriptionPlan requested)
        {
            if (requested.MonthlyFee != current.MonthlyFee)
                return requested.MonthlyFee > current.MonthlyFee ? SubscriptionRequestType.Upgrade : SubscriptionRequestType.Downgrade;

            int Size(SubscriptionPlan p) => p.MaxUsers + p.MaxBranches * 100 + (p.HasBusinessIntelligence ? 1000 : 0);
            return Size(requested) >= Size(current) ? SubscriptionRequestType.Upgrade : SubscriptionRequestType.Downgrade;
        }
    }
}