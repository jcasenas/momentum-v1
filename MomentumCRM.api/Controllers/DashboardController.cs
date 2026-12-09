using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using MomentumCRM.api.services;
using MomentumCRM.domain.dtos;
using MomentumCRM.domain.enums;
using MomentumCRM.infrastructure.data;

namespace MomentumCRM.api.Controllers
{
    // Admin and Manager
    [ApiController]
    [Authorize]
    [Route("api/dashboard")]
    public class DashboardController : ControllerBase
    {
        private readonly TenantDbContextFactory _tenants;
        private readonly MasterCrmDbContext _master;

        public DashboardController(TenantDbContextFactory tenants, MasterCrmDbContext master)
        {
            _tenants = tenants;
            _master = master;
        }

        // GET api/dashboard?weeks=6&branchId=2
        [HttpGet]
        public ActionResult<DashboardDto> Get(int weeks = 6, int? branchId = null)
        {
            var session = TokenService.ReadSession(User);
            if (session.Role != Role.Admin && session.Role != Role.Manager) return Forbid();

            using var ctx = _tenants.Create(session.CompanyCode, session.ServerName, session.DatabaseName);
            var dashboard = new DashboardService(ctx, session).Build(weeks, branchId);

            // Without Business Intelligence the agency gets the number cards and the two lists only,
            // so the chart data is cleared here and not just hidden on the screen
            if (!PlanFeatures.For(_master, session.CompanyId).BusinessIntelligence)
            {
                dashboard.OutputByWeek.Clear();
                dashboard.Platforms.Clear();
                dashboard.Pipeline.Clear();
                dashboard.Revenue.Clear();
                dashboard.OutputTotal = 0;
                dashboard.RevenueTarget = 0;
                dashboard.RevenueTotal = 0;
            }
            return dashboard;
        }
    }
}