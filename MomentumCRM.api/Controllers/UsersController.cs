using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MomentumCRM.api.services;
using MomentumCRM.domain.entities;
using MomentumCRM.domain.enums;
using MomentumCRM.domain.rules;
using MomentumCRM.domain.session;
using MomentumCRM.infrastructure.data;
using MomentumCRM.infrastructure.repositories;

namespace MomentumCRM.api.Controllers
{
    // Admin only. Every action works on the agency named in the login token.
    // A team member lives in two places: the login (Identity, in Master) and the employee profile (the tenant database).
    // Usernames are saved with the agency prefix ("c.maria") so they can't clash between agencies.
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

        // GET api/users?includeArchived=true   (archived users are left out unless asked for)
        [HttpGet]
        public async Task<ActionResult<List<Employee>>> List(bool includeArchived = false)
        {
            var session = TokenService.ReadSession(User);
            if (session.Role != Role.Admin) return Forbid();

            using var ctx = _tenants.Create(session.CompanyCode, session.ServerName, session.DatabaseName);
            var employees = new EmployeeRepository(ctx).GetAll().Where(e => includeArchived || !e.IsArchived).ToList();
            var ids = employees.Select(e => e.IdentityUserId).ToList();

            // Usernames are in Master, so look them up there
            var names = await _users.Users
                .Where(u => ids.Contains(u.Id))
                .Select(u => new { u.Id, u.UserName })
                .ToListAsync();
            var lookup = names.ToDictionary(n => n.Id, n => n.UserName ?? "");

            return employees
                .Select(e => ForScreen(e, lookup.TryGetValue(e.IdentityUserId, out var name) ? name : ""))
                .ToList();
        }

        // POST api/users   (returns the new employee id)
        [HttpPost]
        public async Task<ActionResult<int>> Add(Employee x)
        {
            var session = TokenService.ReadSession(User);
            if (session.Role != Role.Admin) return Forbid();

            using var ctx = _tenants.Create(session.CompanyCode, session.ServerName, session.DatabaseName);
            var repo = new EmployeeRepository(ctx);

            var errors = UserRules.Validate(x, true, session.BranchingEnabled, session.CountryCode);
            if (errors.Count == 0) CheckBranch(repo, x.BranchId, errors);
            if (errors.Count == 0 && x.IsActive) CheckUserLimit(session, repo, errors);

            string username = session.CompanyCode.ToLower() + "." + (x.Username ?? "").Trim().ToLower();
            if (errors.Count == 0 && await _users.FindByNameAsync(username) != null)
                errors.Add("That username is already taken.");
            if (errors.Count > 0) return BadRequest(new { Errors = errors });

            var identity = new IdentityUser { UserName = username };
            var created = await _users.CreateAsync(identity, x.Password!);
            if (!created.Succeeded)
                return BadRequest(new { Errors = created.Errors.Select(e => e.Description).ToList() });

            // Two databases can't share one transaction, so undo the login if the rest fails
            try
            {
                _master.UserCompanies.Add(new UserCompany { IdentityUserId = identity.Id, CompanyId = session.CompanyId });
                await _master.SaveChangesAsync();

                return repo.Add(new Employee
                {
                    IdentityUserId = identity.Id,
                    FullName = x.FullName.Trim(),
                    Email = Clean(x.Email),
                    MobileNumber = Phone(session, x.MobileNumber),
                    Role = x.Role,
                    StaffType = x.Role == Role.Staff ? x.StaffType : null,
                    BranchId = x.BranchId,
                    IsActive = x.IsActive
                });
            }
            catch (Exception)
            {
                await _users.DeleteAsync(identity);
                return BadRequest(new { Errors = new List<string> { "Could not create the user. Please try again." } });
            }
        }

        // PUT api/users/5   (the username and password are not changed here)
        [HttpPut("{id}")]
        public IActionResult Update(int id, Employee x)
        {
            var session = TokenService.ReadSession(User);
            if (session.Role != Role.Admin) return Forbid();

            using var ctx = _tenants.Create(session.CompanyCode, session.ServerName, session.DatabaseName);
            var repo = new EmployeeRepository(ctx);

            var e = repo.Find(id);
            if (e == null) return NotFound();
            if (e.IsArchived) return BadRequest(new { Errors = new List<string> { "An archived user can't be edited. Restore them first." } });

            var errors = UserRules.Validate(x, false, session.BranchingEnabled, session.CountryCode);
            if (errors.Count == 0) CheckBranch(repo, x.BranchId, errors);
            if (errors.Count == 0) CheckLastAdmin(session, repo, e, x.Role, x.IsActive, errors);
            if (errors.Count == 0 && !e.IsActive && x.IsActive) CheckUserLimit(session, repo, errors);
            if (errors.Count > 0) return BadRequest(new { Errors = errors });

            e.FullName = x.FullName.Trim();
            e.Email = Clean(x.Email);
            e.MobileNumber = Phone(session, x.MobileNumber);
            e.Role = x.Role;
            e.StaffType = x.Role == Role.Staff ? x.StaffType : null;
            e.BranchId = x.BranchId;
            e.IsActive = x.IsActive;
            repo.Save();
            return NoContent();
        }

        // PUT api/users/5/password
        [HttpPut("{id}/password")]
        public async Task<IActionResult> SetPassword(int id, Employee request)
        {
            var session = TokenService.ReadSession(User);
            if (session.Role != Role.Admin) return Forbid();

            using var ctx = _tenants.Create(session.CompanyCode, session.ServerName, session.DatabaseName);
            var e = new EmployeeRepository(ctx).Find(id);
            if (e == null) return NotFound();
            if (e.IsArchived) return BadRequest(new { Errors = new List<string> { "An archived user can't have their password changed. Restore them first." } });

            var errors = UserRules.ValidatePassword(request.Password);
            if (errors.Count > 0) return BadRequest(new { Errors = errors });

            var user = await _users.FindByIdAsync(e.IdentityUserId);
            if (user == null)
                return BadRequest(new { Errors = new List<string> { "The login for this user was not found." } });

            // Check the new password first, so a rejected one never leaves the user without a password
            foreach (var validator in _users.PasswordValidators)
            {
                var check = await validator.ValidateAsync(_users, user, request.Password);
                if (!check.Succeeded) errors.AddRange(check.Errors.Select(x => x.Description));
            }
            if (errors.Count > 0) return BadRequest(new { Errors = errors });

            var removed = await _users.RemovePasswordAsync(user);
            if (!removed.Succeeded)
                return BadRequest(new { Errors = removed.Errors.Select(x => x.Description).ToList() });

            var added = await _users.AddPasswordAsync(user, request.Password!);
            if (!added.Succeeded)
                return BadRequest(new { Errors = added.Errors.Select(x => x.Description).ToList() });

            return NoContent();
        }

        // PUT api/users/5/archive?archived=true
        // Archive is the soft delete: the person is deactivated (so they can't sign in) and kept, with all their history.
        // archived=false restores them. They stay inactive until the Admin sets them Active in Edit.
        // Refused for yourself, the last active Admin, and a Manager who still handles customers.
        [HttpPut("{id}/archive")]
        public IActionResult Archive(int id, bool archived = true)
        {
            var session = TokenService.ReadSession(User);
            if (session.Role != Role.Admin) return Forbid();

            using var ctx = _tenants.Create(session.CompanyCode, session.ServerName, session.DatabaseName);
            var repo = new EmployeeRepository(ctx);

            var e = repo.Find(id);
            if (e == null) return NotFound();
            if (e.IsArchived == archived) return NoContent();

            if (archived)
            {
                var errors = new List<string>();
                if (e.EmployeeId == session.EmployeeId)
                    errors.Add("You can't archive your own account.");
                else
                    CheckLastAdmin(session, repo, e, Role.Staff, false, errors);

                if (errors.Count == 0 && e.Role == Role.Manager)
                {
                    int handled = ctx.Customers.Count(c => c.ManagerId == e.EmployeeId && !c.IsArchived);
                    if (handled > 0)
                        errors.Add("This Manager still handles " + handled + (handled == 1 ? " customer" : " customers") + ". Reassign them to another Manager first.");
                }
                if (errors.Count > 0) return BadRequest(new { Errors = errors });

                e.IsArchived = true;
                e.IsActive = false;
            }
            else
            {
                e.IsArchived = false;    // stays inactive until the Admin activates them
            }

            LapseService.Touch(e);
            repo.Save();
            return NoContent();
        }

        // =============== helpers ===============
        // The plan allows a number of active users
        private void CheckUserLimit(UserSession session, EmployeeRepository repo, List<string> errors)
        {
            var subscription = _master.CompanySubscriptions
                .AsNoTracking()
                .Include(s => s.Plan)
                .Where(s => s.CompanyId == session.CompanyId && s.Status == SubscriptionStatus.Active)
                .OrderByDescending(s => s.StartDate)
                .FirstOrDefault();

            if (subscription?.Plan != null && repo.CountActive() >= subscription.Plan.MaxUsers)
                errors.Add("Your " + subscription.Plan.Name + " plan allows up to " + subscription.Plan.MaxUsers + " active users.");
        }

        private static void CheckBranch(EmployeeRepository repo, int? branchId, List<string> errors)
        {
            if (branchId != null && repo.FindBranch(branchId.Value) == null)
                errors.Add("Select a valid branch.");
        }

        // An Admin can't lock themselves out, and the agency always keeps one active Admin
        private static void CheckLastAdmin(UserSession session, EmployeeRepository repo, Employee e, Role newRole, bool newActive, List<string> errors)
        {
            bool leavingAdmin = e.Role == Role.Admin && e.IsActive && (newRole != Role.Admin || !newActive);
            if (!leavingAdmin) return;

            if (e.EmployeeId == session.EmployeeId)
                errors.Add("You can't deactivate or demote yourself.");
            else if (!repo.AnotherActiveAdmin(e.EmployeeId))
                errors.Add("There must be at least one active Admin.");
        }

        private static string? Clean(string? s)
        {
            return string.IsNullOrWhiteSpace(s) ? null : s.Trim();
        }

        // Saved the way the agency's country writes it ("+63 932 342 1028"). UserRules has already checked it.
        private static string? Phone(UserSession session, string? raw)
        {
            return PhoneFormats.TryNormalize(session.CountryCode, raw ?? "", out var formatted, out _) && formatted.Length > 0
                ? formatted
                : null;
        }

        // Login name and branch name for the screen. The Master login id and the navigation property stay on the server.
        private static Employee ForScreen(Employee e, string username)
        {
            e.Username = username;
            e.BranchName = e.Branch?.Name;
            e.IdentityUserId = string.Empty;
            e.Branch = null;
            return e;
        }
    }
}