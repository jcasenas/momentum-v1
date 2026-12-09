using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using MomentumCRM.api.services;
using MomentumCRM.domain.dtos;
using MomentumCRM.domain.enums;
using MomentumCRM.infrastructure.data;

namespace MomentumCRM.api.Controllers
{
    // Admin only. Every action works on the agency named in the login token.
    [ApiController]
    [Authorize]
    [Route("api/users")]
    public class UsersController : ControllerBase
    {
        private readonly UserManager<IdentityUser> _users;
        private readonly MasterCrmDbContext _master;
        private readonly TenantDbContextFactory _tenants;

        public UsersController(UserManager<IdentityUser> users, MasterCrmDbContext master, TenantDbContextFactory tenants)
        {
            _users = users;
            _master = master;
            _tenants = tenants;
        }

        // GET api/users
        [HttpGet]
        public async Task<ActionResult<List<UserDto>>> List()
        {
            var session = TokenService.ReadSession(User);
            if (session.Role != Role.Admin) return Forbid();

            using var ctx = _tenants.Create(session.CompanyCode, session.ServerName, session.DatabaseName);
            return await new UserAdminService(_users, _master, ctx, session).ListAsync();
        }

        // POST api/users   (returns the new employee id)
        [HttpPost]
        public async Task<ActionResult<int>> Add(UserDto dto)
        {
            var session = TokenService.ReadSession(User);
            if (session.Role != Role.Admin) return Forbid();

            using var ctx = _tenants.Create(session.CompanyCode, session.ServerName, session.DatabaseName);
            var errors = new List<string>();
            int? id = await new UserAdminService(_users, _master, ctx, session).AddAsync(dto, errors);
            if (id == null) return BadRequest(new ErrorResponse { Errors = errors });
            return id.Value;
        }

        // PUT api/users/5
        [HttpPut("{id}")]
        public IActionResult Update(int id, UserDto dto)
        {
            var session = TokenService.ReadSession(User);
            if (session.Role != Role.Admin) return Forbid();

            using var ctx = _tenants.Create(session.CompanyCode, session.ServerName, session.DatabaseName);
            var errors = new List<string>();
            if (!new UserAdminService(_users, _master, ctx, session).Update(id, dto, errors)) return NotFound();
            if (errors.Count > 0) return BadRequest(new ErrorResponse { Errors = errors });
            return NoContent();
        }

        // PUT api/users/5/password
        [HttpPut("{id}/password")]
        public async Task<IActionResult> SetPassword(int id, PasswordRequest request)
        {
            var session = TokenService.ReadSession(User);
            if (session.Role != Role.Admin) return Forbid();

            using var ctx = _tenants.Create(session.CompanyCode, session.ServerName, session.DatabaseName);
            var errors = new List<string>();
            if (!await new UserAdminService(_users, _master, ctx, session).SetPasswordAsync(id, request.NewPassword, errors))
                return NotFound();
            if (errors.Count > 0) return BadRequest(new ErrorResponse { Errors = errors });
            return NoContent();
        }

        // DELETE api/users/5
        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            var session = TokenService.ReadSession(User);
            if (session.Role != Role.Admin) return Forbid();

            using var ctx = _tenants.Create(session.CompanyCode, session.ServerName, session.DatabaseName);
            var errors = new List<string>();
            var result = await new UserAdminService(_users, _master, ctx, session).DeleteAsync(id, errors);
            if (errors.Count > 0) return BadRequest(new ErrorResponse { Errors = errors });

            switch (result)
            {
                case DeleteResult.NotFound:
                    return NotFound();
                case DeleteResult.InUse:
                    return Conflict(new ErrorResponse
                    {
                        Errors = new List<string> { "This user has customers, interactions or resolutions on record. Deactivate them instead of deleting." }
                    });
                default:
                    return NoContent();
            }
        }
    }
}