using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using MomentumCRM.api.services;
using MomentumCRM.domain.dtos;
using MomentumCRM.domain.enums;
using MomentumCRM.infrastructure.data;

namespace MomentumCRM.api.Controllers
{
    // Admin and Manager. kind is payments, interactions, production, contracts or requests.
    [ApiController]
    [Authorize]
    [Route("api/reports")]
    public class ReportsController : ControllerBase
    {
        private readonly TenantDbContextFactory _tenants;
        private readonly MasterCrmDbContext _master;

        public ReportsController(TenantDbContextFactory tenants, MasterCrmDbContext master)
        {
            _tenants = tenants;
            _master = master;
        }

        // GET api/reports/payments?from=2026-11-01&to=2026-11-30&branchId=2
        [HttpGet("{kind}")]
        public ActionResult<ReportDto> Get(string kind, DateTime from, DateTime to, int? branchId)
        {
            var session = TokenService.ReadSession(User);
            if (session.Role != Role.Admin && session.Role != Role.Manager) return Forbid();
            if (!PlanFeatures.For(_master, session.CompanyId).BusinessIntelligence)
                return StatusCode(403, new ErrorResponse { Errors = new List<string> { "Business Intelligence isn't included in your plan." } });

            if (!ReportService.Kinds.Contains(kind.ToLower()))
                return NotFound();
            if (to.Date < from.Date)
                return BadRequest(new ErrorResponse { Errors = new List<string> { "The end date can't be before the start date." } });
            if ((to.Date - from.Date).Days > 400)
                return BadRequest(new ErrorResponse { Errors = new List<string> { "Choose a period of 400 days or less." } });

            using var ctx = _tenants.Create(session.CompanyCode, session.ServerName, session.DatabaseName);
            var report = new ReportService(ctx, session).Build(kind, from, to, branchId);
            if (report == null) return NotFound();
            return report;
        }
    }
}