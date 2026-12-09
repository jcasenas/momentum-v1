using Microsoft.AspNetCore.Identity;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using MomentumCRM.domain.dtos;
using MomentumCRM.domain.enums;
using MomentumCRM.infrastructure.data;

namespace MomentumCRM.api.services
{
    // Login with username and password only:
    // Master (Identity) checks the password -> UserCompanies says which company -> CompanyDatabases says which database
    // -> that tenant database holds the employee profile (role, branch).
    public class AuthService
    {
        public const string SuperAdminUsername = "superadmin";
        private const string BadLogin = "Invalid username or password.";

        private readonly MasterCrmDbContext _master;
        private readonly UserManager<IdentityUser> _users;
        private readonly TenantDbContextFactory _tenants;

        public AuthService(MasterCrmDbContext master, UserManager<IdentityUser> users, TenantDbContextFactory tenants)
        {
            _master = master;
            _users = users;
            _tenants = tenants;
        }

        public async Task<LoginResponse> LoginAsync(string username, string password)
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

                return new LoginResponse
                {
                    Success = true,
                    NeedsTerms = needsTerms,
                    Session = new UserSession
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
                        BranchingEnabled = branching
                    }
                };
            }
            catch (SqlException)
            {
                return Fail("Cannot reach the database. Check the connection settings in appsettings.json.");
            }
        }

        private async Task<LoginResponse> SuperAdminLoginAsync(IdentityUser user)
        {
            return new LoginResponse
            {
                Success = true,
                NeedsTerms = await NeedsTermsAsync(user.Id),
                Session = new UserSession
                {
                    EmployeeId = 0,
                    IdentityUserId = user.Id,
                    FullName = "System Super Admin",
                    Username = user.UserName ?? SuperAdminUsername,
                    Role = Role.SuperAdmin,
                    CompanyId = 0,
                    CompanyName = "Momentum Platform"
                }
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

        private static LoginResponse Fail(string message)
        {
            return new LoginResponse { Success = false, Message = message };
        }
    }
}