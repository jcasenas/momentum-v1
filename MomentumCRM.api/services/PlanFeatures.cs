using Microsoft.EntityFrameworkCore;
using MomentumCRM.domain.dtos;
using MomentumCRM.domain.enums;
using MomentumCRM.infrastructure.data;

namespace MomentumCRM.api.services
{
    // What an agency's current plan includes. Read from Master on every call, so a plan change applies at once.
    public static class PlanFeatures
    {
        public static FeaturesDto For(MasterCrmDbContext master, int companyId)
        {
            var plan = master.CompanySubscriptions
                .AsNoTracking()
                .Include(s => s.Plan)
                .Where(s => s.CompanyId == companyId && s.Status == SubscriptionStatus.Active)
                .OrderByDescending(s => s.StartDate)
                .Select(s => s.Plan)
                .FirstOrDefault();

            // No plan found: login is already blocked without a subscription, so don't lock anything here
            if (plan == null) return new FeaturesDto { BusinessIntelligence = true, Branching = false };

            return new FeaturesDto { BusinessIntelligence = plan.HasBusinessIntelligence, Branching = plan.MaxBranches > 0 };
        }
    }
}