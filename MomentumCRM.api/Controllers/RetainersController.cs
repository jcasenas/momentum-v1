using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using MomentumCRM.api.services;
using MomentumCRM.domain.dtos;
using MomentumCRM.domain.enums;
using MomentumCRM.infrastructure.data;

namespace MomentumCRM.api.Controllers
{
    // Admin and Manager only. A Manager only sees retainers of their own branch.
    [ApiController]
    [Authorize]
    [Route("api/retainers")]
    public class RetainersController : ControllerBase
    {
        private readonly TenantDbContextFactory _tenants;

        public RetainersController(TenantDbContextFactory tenants)
        {
            _tenants = tenants;
        }

        // GET api/retainers?branchId=2
        [HttpGet]
        public ActionResult<List<RetainerDto>> List(int? branchId, bool archived = false)
        {
            var session = TokenService.ReadSession(User);
            if (session.Role == Role.Staff) return Forbid();

            using var ctx = _tenants.Create(session.CompanyCode, session.ServerName, session.DatabaseName);
            return new AgreementService(ctx, session).Retainers(branchId, archived);
        }

        // POST api/retainers   (returns the new id)
        [HttpPost]
        public ActionResult<int> Add(RetainerDto dto)
        {
            var session = TokenService.ReadSession(User);
            if (session.Role == Role.Staff) return Forbid();

            using var ctx = _tenants.Create(session.CompanyCode, session.ServerName, session.DatabaseName);
            var errors = new List<string>();
            int? id = new AgreementService(ctx, session).AddRetainer(dto, errors);
            if (id == null) return BadRequest(new ErrorResponse { Errors = errors });
            return id.Value;
        }

        // PUT api/retainers/5
        [HttpPut("{id}")]
        public IActionResult Update(int id, RetainerDto dto)
        {
            var session = TokenService.ReadSession(User);
            if (session.Role == Role.Staff) return Forbid();

            using var ctx = _tenants.Create(session.CompanyCode, session.ServerName, session.DatabaseName);
            var errors = new List<string>();
            if (!new AgreementService(ctx, session).UpdateRetainer(id, dto, errors)) return NotFound();
            if (errors.Count > 0) return BadRequest(new ErrorResponse { Errors = errors });
            return NoContent();
        }

        // PUT api/retainers/5/archive?archived=true   (archived=false restores it)
        [HttpPut("{id}/archive")]
        public IActionResult Archive(int id, bool archived = true)
        {
            var session = TokenService.ReadSession(User);
            if (session.Role == Role.Staff) return Forbid();

            using var ctx = _tenants.Create(session.CompanyCode, session.ServerName, session.DatabaseName);
            var errors = new List<string>();
            if (!new AgreementService(ctx, session).SetRetainerArchived(id, archived, errors)) return NotFound();
            if (errors.Count > 0) return BadRequest(new ErrorResponse { Errors = errors });
            return NoContent();
        }
    }
}