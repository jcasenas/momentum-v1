using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using MomentumCRM.domain.dtos;
using MomentumCRM.domain.entities;
using MomentumCRM.domain.rules;
using MomentumCRM.infrastructure.data;

namespace MomentumCRM.api.Controllers
{
    // Super Admin only: the subscription plans agencies can have. Plans are archived, never deleted.
    [ApiController]
    [Authorize(Roles = "SuperAdmin")]
    [Route("api/plans")]
    public class PlansController : ControllerBase
    {
        private readonly MasterCrmDbContext _master;

        public PlansController(MasterCrmDbContext master)
        {
            _master = master;
        }

        // GET api/plans?archived=false   (the plans, with how many agencies use each; archived=true = archived plans only)
        [HttpGet]
        public ActionResult<List<SubscriptionPlan>> List(bool archived = false)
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
                .Select(p => new SubscriptionPlan
                {
                    SubscriptionPlanId = p.SubscriptionPlanId,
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

        // POST api/plans   (returns the new id)
        [HttpPost]
        public ActionResult<int> Add(SubscriptionPlan request)
        {
            var errors = Check(request, 0);
            if (errors.Count > 0) return BadRequest(new ErrorResponse { Errors = errors });

            var plan = new SubscriptionPlan
            {
                Name = request.Name.Trim(),
                MonthlyFee = request.MonthlyFee,
                MaxUsers = request.MaxUsers,
                MaxBranches = request.MaxBranches,
                HasBusinessIntelligence = request.HasBusinessIntelligence,
                IsActive = request.IsActive
            };
            _master.SubscriptionPlans.Add(plan);
            _master.SaveChanges();
            return plan.SubscriptionPlanId;
        }

        // PUT api/plans/2
        [HttpPut("{id}")]
        public IActionResult Update(int id, SubscriptionPlan request)
        {
            var plan = _master.SubscriptionPlans.Find(id);
            if (plan == null) return NotFound();

            if (plan.IsArchived)
                return BadRequest(new ErrorResponse { Errors = new List<string> { "This plan is archived. Restore it before editing it." } });

            var errors = Check(request, id);
            if (errors.Count > 0) return BadRequest(new ErrorResponse { Errors = errors });

            plan.Name = request.Name.Trim();
            plan.MonthlyFee = request.MonthlyFee;
            plan.MaxUsers = request.MaxUsers;
            plan.MaxBranches = request.MaxBranches;
            plan.HasBusinessIntelligence = request.HasBusinessIntelligence;
            plan.IsActive = request.IsActive;
            _master.SaveChanges();
            return NoContent();
        }

        // PUT api/plans/2/archive?archived=true   (archived=false restores it)
        // Archiving hides a plan and stops it going to new agencies. Agencies already on it keep it.
        [HttpPut("{id}/archive")]
        public IActionResult Archive(int id, bool archived = true)
        {
            var plan = _master.SubscriptionPlans.Find(id);
            if (plan == null) return NotFound();

            plan.IsArchived = archived;
            _master.SaveChanges();
            return NoContent();
        }

        private List<string> Check(SubscriptionPlan request, int planId)
        {
            var errors = PlatformRules.ValidatePlan(request);
            if (errors.Count == 0 && _master.SubscriptionPlans.Any(p => p.Name == request.Name.Trim() && p.SubscriptionPlanId != planId))
                errors.Add("A plan with this name already exists (it may be archived).");
            return errors;
        }
    }
}