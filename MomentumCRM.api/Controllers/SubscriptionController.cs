using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using MomentumCRM.api.services;
using MomentumCRM.domain.dtos;
using MomentumCRM.domain.enums;
using MomentumCRM.infrastructure.data;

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

        // GET api/subscription
        [HttpGet]
        public ActionResult<SubscriptionDto> Get()
        {
            var session = TokenService.ReadSession(User);
            if (session.Role != Role.Admin) return Forbid();

            using var ctx = _tenants.Create(session.CompanyCode, session.ServerName, session.DatabaseName);
            return new SubscriptionService(_master, ctx, session).GetSubscription();
        }
    }
}