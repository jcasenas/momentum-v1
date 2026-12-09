using MomentumCRM.domain.dtos;
using MomentumCRM.domain.entities;
using MomentumCRM.domain.rules;
using MomentumCRM.infrastructure.data;

namespace MomentumCRM.api.services
{
    // Subscription plans, for the Super Admin
    public class PlanAdminService
    {
        private readonly MasterCrmDbContext _master;

        public PlanAdminService(MasterCrmDbContext master)
        {
            _master = master;
        }

        // archived false = the normal list, true = archived plans only
        public List<PlanDto> List(bool archived = false)
        {
            var counts = _master.CompanySubscriptions
                .GroupBy(s => s.SubscriptionPlanId)
                .Select(g => new { PlanId = g.Key, Count = g.Count() })
                .ToList()
                .ToDictionary(x => x.PlanId, x => x.Count);

            return _master.SubscriptionPlans
                .Where(p => p.IsArchived == archived)
                .OrderBy(p => p.MonthlyFee)
                .ToList()
                .Select(p => new PlanDto
                {
                    Id = p.SubscriptionPlanId,
                    Name = p.Name,
                    MonthlyFee = p.MonthlyFee,
                    MaxUsers = p.MaxUsers,
                    MaxBranches = p.MaxBranches,
                    HasBusinessIntelligence = p.HasBusinessIntelligence,
                    IsActive = p.IsActive,
                    IsArchived = p.IsArchived,
                    AgenciesUsing = counts.TryGetValue(p.SubscriptionPlanId, out var n) ? n : 0
                })
                .ToList();
        }

        public int? Add(PlanDto dto, List<string> errors)
        {
            Check(dto, 0, errors);
            if (errors.Count > 0) return null;

            var plan = new SubscriptionPlan
            {
                Name = dto.Name.Trim(),
                MonthlyFee = dto.MonthlyFee,
                MaxUsers = dto.MaxUsers,
                MaxBranches = dto.MaxBranches,
                HasBusinessIntelligence = dto.HasBusinessIntelligence,
                IsActive = dto.IsActive
            };
            _master.SubscriptionPlans.Add(plan);
            _master.SaveChanges();
            return plan.SubscriptionPlanId;
        }

        // false = not found
        public bool Update(int planId, PlanDto dto, List<string> errors)
        {
            var plan = _master.SubscriptionPlans.Find(planId);
            if (plan == null) return false;

            if (plan.IsArchived)
            {
                errors.Add("This plan is archived. Restore it before editing it.");
                return true;
            }

            Check(dto, planId, errors);
            if (errors.Count > 0) return true;

            plan.Name = dto.Name.Trim();
            plan.MonthlyFee = dto.MonthlyFee;
            plan.MaxUsers = dto.MaxUsers;
            plan.MaxBranches = dto.MaxBranches;
            plan.HasBusinessIntelligence = dto.HasBusinessIntelligence;
            plan.IsActive = dto.IsActive;
            _master.SaveChanges();
            return true;
        }

        // Plans are never removed: archiving hides a plan and stops it going to new agencies.
        // Agencies already on it keep it. false = not found.
        public bool SetArchived(int planId, bool archived)
        {
            var plan = _master.SubscriptionPlans.Find(planId);
            if (plan == null) return false;

            plan.IsArchived = archived;
            _master.SaveChanges();
            return true;
        }

        private void Check(PlanDto dto, int planId, List<string> errors)
        {
            errors.AddRange(PlatformRules.ValidatePlan(dto));
            if (errors.Count == 0 && _master.SubscriptionPlans.Any(p => p.Name == dto.Name.Trim() && p.SubscriptionPlanId != planId))
                errors.Add("A plan with this name already exists (it may be archived).");
        }
    }
}