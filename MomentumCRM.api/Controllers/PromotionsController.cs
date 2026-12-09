using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using MomentumCRM.api.services;
using MomentumCRM.domain.dtos;
using MomentumCRM.domain.enums;
using MomentumCRM.infrastructure.data;

namespace MomentumCRM.api.Controllers
{
    // Admin and Manager can read promotions (for the retainer dropdown). Only Admin can change them.
    [ApiController]
    [Authorize]
    [Route("api/promotions")]
    public class PromotionsController : ControllerBase
    {
        private readonly TenantDbContextFactory _tenants;

        public PromotionsController(TenantDbContextFactory tenants)
        {
            _tenants = tenants;
        }

        // GET api/promotions?activeOnly=true
        [HttpGet]
        public ActionResult<List<PromotionDto>> List(bool activeOnly)
        {
            var session = TokenService.ReadSession(User);
            if (session.Role == Role.Staff) return Forbid();

            using var ctx = _tenants.Create(session.CompanyCode, session.ServerName, session.DatabaseName);
            return new PromotionService(ctx).List(activeOnly);
        }

        // POST api/promotions   (returns the new id)
        [HttpPost]
        public ActionResult<int> Add(PromotionDto dto)
        {
            var session = TokenService.ReadSession(User);
            if (session.Role != Role.Admin) return Forbid();

            using var ctx = _tenants.Create(session.CompanyCode, session.ServerName, session.DatabaseName);
            var errors = new List<string>();
            int? id = new PromotionService(ctx).Add(dto, errors);
            if (id == null) return BadRequest(new ErrorResponse { Errors = errors });
            return id.Value;
        }

        // PUT api/promotions/4
        [HttpPut("{id}")]
        public IActionResult Update(int id, PromotionDto dto)
        {
            var session = TokenService.ReadSession(User);
            if (session.Role != Role.Admin) return Forbid();

            using var ctx = _tenants.Create(session.CompanyCode, session.ServerName, session.DatabaseName);
            var errors = new List<string>();
            if (!new PromotionService(ctx).Update(id, dto, errors)) return NotFound();
            if (errors.Count > 0) return BadRequest(new ErrorResponse { Errors = errors });
            return NoContent();
        }

        // PUT api/promotions/4/active?isActive=false
        [HttpPut("{id}/active")]
        public IActionResult SetActive(int id, bool isActive)
        {
            var session = TokenService.ReadSession(User);
            if (session.Role != Role.Admin) return Forbid();

            using var ctx = _tenants.Create(session.CompanyCode, session.ServerName, session.DatabaseName);
            if (!new PromotionService(ctx).SetActive(id, isActive)) return NotFound();
            return NoContent();
        }

        // DELETE api/promotions/4
        [HttpDelete("{id}")]
        public IActionResult Delete(int id)
        {
            var session = TokenService.ReadSession(User);
            if (session.Role != Role.Admin) return Forbid();

            using var ctx = _tenants.Create(session.CompanyCode, session.ServerName, session.DatabaseName);
            switch (new PromotionService(ctx).Delete(id))
            {
                case DeleteResult.NotFound:
                    return NotFound();
                case DeleteResult.InUse:
                    return Conflict(new ErrorResponse
                    {
                        Errors = new List<string> { "This promotion is used by retainers. Switch it off instead of deleting it." }
                    });
                default:
                    return NoContent();
            }
        }
    }
}