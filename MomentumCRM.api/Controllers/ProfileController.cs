using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MomentumCRM.api.services;
using MomentumCRM.domain.entities;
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

        // GET api/profile   (an Employee with Username, BranchName and CompanyName filled in for the page)
        [HttpGet]
        public ActionResult<Employee> Get()
        {
            var session = TokenService.ReadSession(User);

            using var ctx = _tenants.Create(session.CompanyCode, session.ServerName, session.DatabaseName);
            var employee = ctx.Employees
                .AsNoTracking()
                .Include(e => e.Branch)
                .FirstOrDefault(e => e.EmployeeId == session.EmployeeId);
            if (employee == null) return NotFound();

            // A fresh Employee with only what the page shows, so the login link and the branch record never leave the server
            return new Employee
            {
                EmployeeId = employee.EmployeeId,
                FullName = employee.FullName,
                Username = session.Username,
                Role = employee.Role,
                StaffType = employee.StaffType,
                Email = employee.Email,
                MobileNumber = employee.MobileNumber,
                BranchName = employee.Branch?.Name,
                CompanyName = session.CompanyName
            };
        }
    }
}