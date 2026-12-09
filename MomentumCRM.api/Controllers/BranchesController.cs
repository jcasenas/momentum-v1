using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using MomentumCRM.api.services;
using MomentumCRM.domain.dtos;
using MomentumCRM.domain.enums;
using MomentumCRM.infrastructure.data;
using MomentumCRM.infrastructure.repositories;

namespace MomentumCRM.api.Controllers
{
    // Everyone can read the branch list (for the dropdowns). Only Admin manages branches.
    [ApiController]
    [Authorize]
    [Route("api/branches")]
    public class BranchesController : ControllerBase
    {
        private readonly TenantDbContextFactory _tenants;
        private readonly MasterCrmDbContext _master;

        public BranchesController(TenantDbContextFactory tenants, MasterCrmDbContext master)
        {
            _tenants = tenants;
            _master = master;
        }

        // GET api/branches. Admin gets every active branch, everyone else only their own.
        // GET api/branches?all=true is for the Settings screen (Admin): every branch with its counts.
        [HttpGet]
        public ActionResult<List<BranchDto>> List(bool all = false)
        {
            var session = TokenService.ReadSession(User);
            using var ctx = _tenants.Create(session.CompanyCode, session.ServerName, session.DatabaseName);

            if (all)
            {
                if (session.Role != Role.Admin) return Forbid();
                return new BranchService(ctx, _master, session).List();
            }

            int? only = session.Role == Role.Admin ? null : session.BranchId;
            return new BranchRepository(ctx).GetActive(only);
        }

        // POST api/branches   (returns the new id)
        [HttpPost]
        public ActionResult<int> Add(BranchDto dto)
        {
            var session = TokenService.ReadSession(User);
            if (session.Role != Role.Admin) return Forbid();

            using var ctx = _tenants.Create(session.CompanyCode, session.ServerName, session.DatabaseName);
            var errors = new List<string>();
            int? id = new BranchService(ctx, _master, session).Add(dto, errors);
            if (id == null) return BadRequest(new ErrorResponse { Errors = errors });
            return id.Value;
        }

        // PUT api/branches/3
        [HttpPut("{id}")]
        public IActionResult Update(int id, BranchDto dto)
        {
            var session = TokenService.ReadSession(User);
            if (session.Role != Role.Admin) return Forbid();

            using var ctx = _tenants.Create(session.CompanyCode, session.ServerName, session.DatabaseName);
            var errors = new List<string>();
            if (!new BranchService(ctx, _master, session).Update(id, dto, errors)) return NotFound();
            if (errors.Count > 0) return BadRequest(new ErrorResponse { Errors = errors });
            return NoContent();
        }

        // DELETE api/branches/3
        [HttpDelete("{id}")]
        public IActionResult Delete(int id)
        {
            var session = TokenService.ReadSession(User);
            if (session.Role != Role.Admin) return Forbid();

            using var ctx = _tenants.Create(session.CompanyCode, session.ServerName, session.DatabaseName);
            switch (new BranchService(ctx, _master, session).Delete(id))
            {
                case DeleteResult.NotFound:
                    return NotFound();
                case DeleteResult.InUse:
                    return Conflict(new ErrorResponse
                    {
                        Errors = new List<string> { "This branch has had users or customers. Deactivate it instead of deleting it." }
                    });
                default:
                    return NoContent();
            }
        }
    }
}