using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using MomentumCRM.api.services;
using MomentumCRM.domain.dtos;
using MomentumCRM.infrastructure.data;

namespace MomentumCRM.api.Controllers
{
    // Any agency user: what the agency's plan includes, so the app can hide pages it doesn't have
    [ApiController]
    [Authorize]
    [Route("api/features")]
    public class FeaturesController : ControllerBase
    {
        private readonly MasterCrmDbContext _master;

        public FeaturesController(MasterCrmDbContext master)
        {
            _master = master;
        }

        // GET api/features
        [HttpGet]
        public ActionResult<FeaturesDto> Get()
        {
            var session = TokenService.ReadSession(User);
            return PlanFeatures.For(_master, session.CompanyId);
        }
    }
}