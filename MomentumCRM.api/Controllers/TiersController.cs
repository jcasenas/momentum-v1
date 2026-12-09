using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using MomentumCRM.api.services;
using MomentumCRM.domain.dtos;
using MomentumCRM.domain.enums;
using MomentumCRM.infrastructure.data;

namespace MomentumCRM.api.Controllers
{
    // Admin and Manager can read tiers (for the retainer dropdown). Only Admin can change them.
    [ApiController]
    [Authorize]
    [Route("api/tiers")]
    public class TiersController : ControllerBase
    {
        private readonly TenantDbContextFactory _tenants;

        public TiersController(TenantDbContextFactory tenants)
        {
            _tenants = tenants;
        }

        // GET api/tiers?activeOnly=true
        [HttpGet]
        public ActionResult<List<TierDto>> List(bool activeOnly, bool archived = false)
        {
            var session = TokenService.ReadSession(User);
            if (session.Role == Role.Staff) return Forbid();

            using var ctx = _tenants.Create(session.CompanyCode, session.ServerName, session.DatabaseName);
            return new AgreementService(ctx, session).Tiers(activeOnly, archived);
        }

        // POST api/tiers   (returns the new id)
        [HttpPost]
        public ActionResult<int> Add(TierDto dto)
        {
            var session = TokenService.ReadSession(User);
            if (session.Role != Role.Admin) return Forbid();

            using var ctx = _tenants.Create(session.CompanyCode, session.ServerName, session.DatabaseName);
            var errors = new List<string>();
            int? id = new AgreementService(ctx, session).AddTier(dto, errors);
            if (id == null) return BadRequest(new ErrorResponse { Errors = errors });
            return id.Value;
        }

        // PUT api/tiers/3
        [HttpPut("{id}")]
        public IActionResult Update(int id, TierDto dto)
        {
            var session = TokenService.ReadSession(User);
            if (session.Role != Role.Admin) return Forbid();

            using var ctx = _tenants.Create(session.CompanyCode, session.ServerName, session.DatabaseName);
            var errors = new List<string>();
            if (!new AgreementService(ctx, session).UpdateTier(id, dto, errors)) return NotFound();
            if (errors.Count > 0) return BadRequest(new ErrorResponse { Errors = errors });
            return NoContent();
        }

        // PUT api/tiers/5/archive?archived=true   (archived=false restores it)
        [HttpPut("{id}/archive")]
        public IActionResult Archive(int id, bool archived = true)
        {
            var session = TokenService.ReadSession(User);
            if (session.Role != Role.Admin) return Forbid();

            using var ctx = _tenants.Create(session.CompanyCode, session.ServerName, session.DatabaseName);
            if (!new AgreementService(ctx, session).SetTierArchived(id, archived)) return NotFound();
            return NoContent();
        }
    }
}