using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MomentumCRM.api.services;
using MomentumCRM.domain.dtos;
using MomentumCRM.infrastructure.data;

namespace MomentumCRM.api.Controllers
{
    // Any agency user (Admin, Manager or Staff) reads their own profile. It is never about anyone else.
    [ApiController]
    [Authorize]
    [Route("api/profile")]
    public class ProfileController : ControllerBase
    {
        private readonly TenantDbContextFactory _tenants;

        public ProfileController(TenantDbContextFactory tenants)
        {
            _tenants = tenants;
        }

        // GET api/profile
        [HttpGet]
        public ActionResult<ProfileDto> Get()
        {
            var session = TokenService.ReadSession(User);

            using var ctx = _tenants.Create(session.CompanyCode, session.ServerName, session.DatabaseName);
            var employee = ctx.Employees
                .AsNoTracking()
                .Include(e => e.Branch)
                .FirstOrDefault(e => e.EmployeeId == session.EmployeeId);
            if (employee == null) return NotFound();

            return new ProfileDto
            {
                FullName = employee.FullName,
                Username = session.Username,
                Role = employee.Role.ToString(),
                StaffType = employee.StaffType?.ToString(),
                Email = employee.Email,
                MobileNumber = employee.MobileNumber,
                BranchName = employee.Branch?.Name,
                CompanyName = session.CompanyName
            };
        }
    }
}