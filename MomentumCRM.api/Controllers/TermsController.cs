using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using MomentumCRM.api.services;
using MomentumCRM.domain.dtos;
using MomentumCRM.domain.enums;
using MomentumCRM.infrastructure.data;

namespace MomentumCRM.api.Controllers
{
    // Everyone logged in, including the Super Admin, can read and accept the latest terms.
    // Only an agency Admin sees who in the agency has accepted them.
    [ApiController]
    [Authorize]
    [Route("api/terms")]
    public class TermsController : ControllerBase
    {
        private readonly MasterCrmDbContext _master;
        private readonly TenantDbContextFactory _tenants;

        public TermsController(MasterCrmDbContext master, TenantDbContextFactory tenants)
        {
            _master = master;
            _tenants = tenants;
        }

        // GET api/terms/latest   (the terms live in Master, so no agency database is needed)
        [HttpGet("latest")]
        public ActionResult<TermsDto> Latest()
        {
            var session = TokenService.ReadSession(User);
            var terms = new SubscriptionService(_master, null, session).LatestTerms();
            if (terms == null) return NotFound();
            return terms;
        }

        // POST api/terms/accept
        [HttpPost("accept")]
        public IActionResult Accept()
        {
            var session = TokenService.ReadSession(User);
            new SubscriptionService(_master, null, session).Accept();
            return NoContent();
        }

        // GET api/terms/versions   (Super Admin: every published version)
        [HttpGet("versions")]
        [Authorize(Roles = "SuperAdmin")]
        public ActionResult<List<TermsVersionDto>> Versions()
        {
            return new TermsAdminService(_master).Versions();
        }

        // POST api/terms/versions   (Super Admin: publish a new version; everyone accepts it at their next login)
        [HttpPost("versions")]
        [Authorize(Roles = "SuperAdmin")]
        public ActionResult<int> Publish(PublishTermsRequest request)
        {
            var errors = new List<string>();
            int? version = new TermsAdminService(_master).Publish(request, errors);
            if (version == null) return BadRequest(new ErrorResponse { Errors = errors });
            return version.Value;
        }

        // GET api/terms/report   (agency Admin)
        [HttpGet("report")]
        public ActionResult<TermsReportDto> Report()
        {
            var session = TokenService.ReadSession(User);
            if (session.Role != Role.Admin) return Forbid();

            using var ctx = _tenants.Create(session.CompanyCode, session.ServerName, session.DatabaseName);
            var report = new SubscriptionService(_master, ctx, session).Report();
            if (report == null) return NotFound();
            return report;
        }
    }
}