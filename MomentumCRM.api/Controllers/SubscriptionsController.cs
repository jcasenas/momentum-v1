using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using MomentumCRM.api.services;
using MomentumCRM.domain.dtos;
using MomentumCRM.infrastructure.data;

namespace MomentumCRM.api.Controllers
{
    // Super Admin only: every agency's subscription
    [ApiController]
    [Authorize(Roles = "SuperAdmin")]
    [Route("api/subscriptions")]
    public class SubscriptionsController : ControllerBase
    {
        private readonly PlatformSubscriptionService _subscriptions;

        public SubscriptionsController(MasterCrmDbContext master, TenantDbContextFactory tenants)
        {
            _subscriptions = new PlatformSubscriptionService(master, tenants);
        }

        // GET api/subscriptions
        [HttpGet]
        public async Task<ActionResult<List<PlatformSubscriptionDto>>> List()
        {
            return await _subscriptions.ListAsync();
        }

        // POST api/subscriptions/3/renew
        [HttpPost("{id}/renew")]
        public async Task<IActionResult> Renew(int id)
        {
            var errors = new List<string>();
            bool ok = await _subscriptions.RenewAsync(id, errors);
            return Result(ok, errors);
        }

        // PUT api/subscriptions/3/plan   body: { "planId": 2 }
        [HttpPut("{id}/plan")]
        public async Task<IActionResult> ChangePlan(int id, ChangePlanRequest request)
        {
            var errors = new List<string>();
            bool ok = await _subscriptions.ChangePlanAsync(id, request.PlanId, errors);
            return Result(ok, errors);
        }

        // POST api/subscriptions/3/cancel
        [HttpPost("{id}/cancel")]
        public async Task<IActionResult> Cancel(int id)
        {
            var errors = new List<string>();
            bool ok = await _subscriptions.CancelAsync(id, errors);
            return Result(ok, errors);
        }

        private IActionResult Result(bool ok, List<string> errors)
        {
            if (errors.Count > 0) return BadRequest(new ErrorResponse { Errors = errors });
            if (!ok) return NotFound();
            return NoContent();
        }
    }
}