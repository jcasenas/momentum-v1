using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using MomentumCRM.api.services;
using MomentumCRM.domain.entities;
using MomentumCRM.domain.enums;
using MomentumCRM.domain.session;
using MomentumCRM.infrastructure.data;

namespace MomentumCRM.api.Controllers
{
    // Login with username and password only:
    // Master (Identity) checks the password -> UserCompanies says which company -> CompanyDatabases says which database
    // -> that tenant database holds the employee profile (role, branch).
    // A good login answers with the UserSession (and its token). A bad one answers 400 with the reason.
    [ApiController]
    [Route("api/auth")]
    public class AuthController : ControllerBase
    {
        public const string SuperAdminUsername = "superadmin";
        private const string BadLogin = "Invalid username or password.";

        private readonly MasterCrmDbContext _master;
        private readonly UserManager<IdentityUser> _users;
        private readonly TenantDbContextFactory _tenants;
        private readonly TokenService _tokens;

        public AuthController(MasterCrmDbContext master, UserManager<IdentityUser> users, TenantDbContextFactory tenants, TokenService tokens)
        {
            _master = master;
            _users = users;
            _tenants = tenants;
            _tokens = tokens;
        }

        // POST api/auth/login   body: { "username": "...", "password": "..." }
        [HttpPost("login")]
        [AllowAnonymous]
        public async Task<ActionResult<UserSession>> Login(Employee request)
        {
            var result = await LoginAsync(request.Username ?? "", request.Password ?? "");
            if (result.Value == null) return result;     // a failure

            result.Value.Token = _tokens.Create(result.Value);
            return result;
        }

        private async Task<ActionResult<UserSession>> LoginAsync(string username, string password)
        {
            if (string.IsNullOrWhiteSpace(username) || string.IsNullOrEmpty(password))
                return Fail("Enter your username and password.");

            try
            {
                var user = await _users.FindByNameAsync(username.Trim());
                if (user == null || !await _users.CheckPasswordAsync(user, password))
                    return Fail(BadLogin);

                // The platform owner sits above the agencies: no agency, no employee record
                if (string.Equals(user.UserName, SuperAdminUsername, StringComparison.OrdinalIgnoreCase))
                    return await SuperAdminLoginAsync(user);

                var link = await _master.UserCompanies
                    .AsNoTracking()
                    .Include(x => x.Company)
                    .FirstOrDefaultAsync(x => x.IdentityUserId == user.Id);
                if (link == null || link.Company == null)
                    return Fail("Your account is not assigned to an agency.");
                if (!link.Company.IsActive)
                    return Fail("This agency is suspended. Contact the system administrator.");

                var database = await _master.CompanyDatabases
                    .AsNoTracking()
                    .FirstOrDefaultAsync(d => d.CompanyId == link.CompanyId && d.IsActive);
                if (database == null)
                    return Fail("No database is set up for this agency.");

                // The agency's latest subscription must be Active and not past its end date
                var subscription = await _master.CompanySubscriptions
                    .AsNoTracking()
                    .Where(s => s.CompanyId == link.CompanyId)
                    .OrderByDescending(s => s.StartDate)
                    .FirstOrDefaultAsync();
                if (subscription == null || subscription.Status != SubscriptionStatus.Active || subscription.EndDate.Date < DateTime.Today)
                    return Fail("Your agency's subscription is not active. Contact the system administrator.");

                using var tenant = _tenants.Create(link.Company.CompanyCode, database.ServerName, database.DatabaseName);

                var employee = await tenant.Employees
                    .AsNoTracking()
                    .FirstOrDefaultAsync(e => e.IdentityUserId == user.Id && e.IsActive);
                if (employee == null)
                    return Fail(BadLogin);

                bool branching = await tenant.Branches.AnyAsync(b => b.IsActive);

                bool needsTerms = await NeedsTermsAsync(user.Id);

                return new UserSession
                {
                    EmployeeId = employee.EmployeeId,
                    IdentityUserId = user.Id,
                    FullName = employee.FullName,
                    Username = user.UserName ?? username,
                    Role = employee.Role,
                    StaffType = employee.StaffType,
                    BranchId = employee.BranchId,
                    CompanyId = link.Company.CompanyId,
                    CompanyCode = link.Company.CompanyCode,
                    CompanyName = link.Company.CompanyName,
                    CountryCode = link.Company.Country,
                    ServerName = database.ServerName,
                    DatabaseName = database.DatabaseName,
                    BranchingEnabled = branching,
                    NeedsTerms = needsTerms
                };
            }
            catch (SqlException)
            {
                return Fail("Cannot reach the database. Check the connection settings in appsettings.json.");
            }
        }

        private async Task<ActionResult<UserSession>> SuperAdminLoginAsync(IdentityUser user)
        {
            return new UserSession
            {
                EmployeeId = 0,
                IdentityUserId = user.Id,
                FullName = "System Super Admin",
                Username = user.UserName ?? SuperAdminUsername,
                Role = Role.SuperAdmin,
                CompanyId = 0,
                CompanyName = "Momentum Platform",
                NeedsTerms = await NeedsTermsAsync(user.Id)
            };
        }

        // Everyone must accept the latest terms and conditions
        private async Task<bool> NeedsTermsAsync(string identityUserId)
        {
            var latest = await _master.TermsVersions
                .AsNoTracking()
                .OrderByDescending(t => t.Version)
                .FirstOrDefaultAsync();

            return latest != null
                && !await _master.TermsAcceptances.AnyAsync(a => a.IdentityUserId == identityUserId && a.TermsVersionId == latest.TermsVersionId);
        }

        private static ActionResult Fail(string message)
        {
            return new BadRequestObjectResult(new { Errors = new List<string> { message } });
        }
    }
}