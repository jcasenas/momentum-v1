using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using MomentumCRM.api.services;
using MomentumCRM.domain.dtos;
using MomentumCRM.domain.enums;
using MomentumCRM.infrastructure.data;

namespace MomentumCRM.api.Controllers
{
    // Everyone in an agency can use it, but Staff only see and act on their own tasks.
    // Assigning the team and deleting are for Admin and Manager.
    [ApiController]
    [Authorize]
    [Route("api/production")]
    public class ProductionController : ControllerBase
    {
        private readonly TenantDbContextFactory _tenants;

        public ProductionController(TenantDbContextFactory tenants)
        {
            _tenants = tenants;
        }

        // GET api/production?branchId=2
        [HttpGet]
        public ActionResult<List<DeliverableDto>> List(int? branchId)
        {
            var session = TokenService.ReadSession(User);
            using var ctx = _tenants.Create(session.CompanyCode, session.ServerName, session.DatabaseName);
            return new ProductionService(ctx, session).List(branchId);
        }

        // GET api/production/staff   (for the team dropdowns)
        [HttpGet("staff")]
        public ActionResult<List<StaffOptionDto>> Staff()
        {
            var session = TokenService.ReadSession(User);
            if (session.Role == Role.Staff) return Forbid();

            using var ctx = _tenants.Create(session.CompanyCode, session.ServerName, session.DatabaseName);
            return new ProductionService(ctx, session).Staff();
        }

        // POST api/production   (returns the new id)
        [HttpPost]
        public ActionResult<int> Create(DeliverableDto dto)
        {
            var session = TokenService.ReadSession(User);
            if (session.Role == Role.Staff) return Forbid();

            using var ctx = _tenants.Create(session.CompanyCode, session.ServerName, session.DatabaseName);
            var errors = new List<string>();
            int? id = new ProductionService(ctx, session).Create(dto, errors);
            if (id == null) return BadRequest(new ErrorResponse { Errors = errors });
            return id.Value;
        }

        // PUT api/production/7
        [HttpPut("{id}")]
        public IActionResult Update(int id, DeliverableDto dto)
        {
            var session = TokenService.ReadSession(User);
            if (session.Role == Role.Staff) return Forbid();

            using var ctx = _tenants.Create(session.CompanyCode, session.ServerName, session.DatabaseName);
            var errors = new List<string>();
            if (!new ProductionService(ctx, session).Update(id, dto, errors)) return NotFound();
            if (errors.Count > 0) return BadRequest(new ErrorResponse { Errors = errors });
            return NoContent();
        }

        // DELETE api/production/7
        [HttpDelete("{id}")]
        public IActionResult Delete(int id)
        {
            var session = TokenService.ReadSession(User);
            if (session.Role == Role.Staff) return Forbid();

            using var ctx = _tenants.Create(session.CompanyCode, session.ServerName, session.DatabaseName);
            var errors = new List<string>();
            if (!new ProductionService(ctx, session).Delete(id, errors)) return NotFound();
            if (errors.Count > 0) return BadRequest(new ErrorResponse { Errors = errors });
            return NoContent();
        }

        // POST api/production/7/action   body: { "action": "SubmitFootage", "link": "https://..." }
        [HttpPost("{id}/action")]
        public IActionResult Act(int id, DeliverableActionRequest request)
        {
            var session = TokenService.ReadSession(User);

            using var ctx = _tenants.Create(session.CompanyCode, session.ServerName, session.DatabaseName);
            var errors = new List<string>();
            if (!new ProductionService(ctx, session).Act(id, request, errors)) return NotFound();
            if (errors.Count > 0) return BadRequest(new ErrorResponse { Errors = errors });
            return NoContent();
        }
    }
}