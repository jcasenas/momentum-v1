using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using MomentumCRM.domain.dtos;
using MomentumCRM.domain.entities;
using MomentumCRM.domain.enums;
using MomentumCRM.domain.rules;
using MomentumCRM.infrastructure.data;
using MomentumCRM.infrastructure.repositories;

namespace MomentumCRM.api.services
{
    // Manages the team of the logged-in Admin's agency. A team member lives in two places:
    // the login (Identity, in Master) and the employee profile (the tenant database).
    // Usernames are saved with the agency prefix ("c.maria") so they can't clash between agencies.
    public class UserAdminService
    {
        private readonly UserManager<IdentityUser> _users;
        private readonly MasterCrmDbContext _master;
        private readonly EmployeeRepository _employees;
        private readonly UserSession _session;

        public UserAdminService(UserManager<IdentityUser> users, MasterCrmDbContext master,
                                TenantCrmDbContext tenant, UserSession session)
        {
            _users = users;
            _master = master;
            _employees = new EmployeeRepository(tenant);
            _session = session;
        }

        public async Task<List<UserDto>> ListAsync()
        {
            var employees = _employees.GetAll();
            var ids = employees.Select(e => e.IdentityUserId).ToList();

            // Usernames are in Master, so look them up there
            var names = await _users.Users
                .Where(u => ids.Contains(u.Id))
                .Select(u => new { u.Id, u.UserName })
                .ToListAsync();
            var lookup = names.ToDictionary(n => n.Id, n => n.UserName ?? "");

            return employees
                .Select(e => ToDto(e, lookup.TryGetValue(e.IdentityUserId, out var name) ? name : ""))
                .ToList();
        }

        // Returns the new employee id, or null with the problems in errors
        public async Task<int?> AddAsync(UserDto dto, List<string> errors)
        {
            errors.AddRange(UserRules.Validate(dto, true, _session.BranchingEnabled, _session.CountryCode));
            if (errors.Count == 0) CheckBranch(dto.BranchId, errors);
            if (errors.Count == 0 && dto.IsActive) CheckUserLimit(errors);

            string username = _session.CompanyCode.ToLower() + "." + dto.Username.Trim().ToLower();
            if (errors.Count == 0 && await _users.FindByNameAsync(username) != null)
                errors.Add("That username is already taken.");
            if (errors.Count > 0) return null;

            var identity = new IdentityUser { UserName = username };
            var created = await _users.CreateAsync(identity, dto.Password!);
            if (!created.Succeeded)
            {
                errors.AddRange(created.Errors.Select(e => e.Description));
                return null;
            }

            // Two databases can't share one transaction, so undo the login if the rest fails
            try
            {
                _master.UserCompanies.Add(new UserCompany { IdentityUserId = identity.Id, CompanyId = _session.CompanyId });
                await _master.SaveChangesAsync();

                return _employees.Add(new Employee
                {
                    IdentityUserId = identity.Id,
                    FullName = dto.FullName.Trim(),
                    Email = Clean(dto.Email),
                    MobileNumber = Phone(dto.MobileNumber),
                    Role = dto.Role,
                    StaffType = dto.Role == Role.Staff ? dto.StaffType : null,
                    BranchId = dto.BranchId,
                    IsActive = dto.IsActive
                });
            }
            catch (Exception)
            {
                await _users.DeleteAsync(identity);
                errors.Add("Could not create the user. Please try again.");
                return null;
            }
        }

        // false = not found. Validation problems go to errors. The username and password are not changed here.
        public bool Update(int employeeId, UserDto dto, List<string> errors)
        {
            var e = _employees.Find(employeeId);
            if (e == null) return false;

            errors.AddRange(UserRules.Validate(dto, false, _session.BranchingEnabled, _session.CountryCode));
            if (errors.Count == 0) CheckBranch(dto.BranchId, errors);
            if (errors.Count == 0) CheckLastAdmin(e, dto.Role, dto.IsActive, errors);
            if (errors.Count == 0 && !e.IsActive && dto.IsActive) CheckUserLimit(errors);
            if (errors.Count > 0) return true;

            e.FullName = dto.FullName.Trim();
            e.Email = Clean(dto.Email);
            e.MobileNumber = Phone(dto.MobileNumber);
            e.Role = dto.Role;
            e.StaffType = dto.Role == Role.Staff ? dto.StaffType : null;
            e.BranchId = dto.BranchId;
            e.IsActive = dto.IsActive;
            _employees.Save();
            return true;
        }

        public async Task<bool> SetPasswordAsync(int employeeId, string newPassword, List<string> errors)
        {
            var e = _employees.Find(employeeId);
            if (e == null) return false;

            errors.AddRange(UserRules.ValidatePassword(newPassword));
            if (errors.Count > 0) return true;

            var user = await _users.FindByIdAsync(e.IdentityUserId);
            if (user == null)
            {
                errors.Add("The login for this user was not found.");
                return true;
            }

            // Check the new password first, so a rejected one never leaves the user without a password
            foreach (var validator in _users.PasswordValidators)
            {
                var check = await validator.ValidateAsync(_users, user, newPassword);
                if (!check.Succeeded) errors.AddRange(check.Errors.Select(x => x.Description));
            }
            if (errors.Count > 0) return true;

            var removed = await _users.RemovePasswordAsync(user);
            if (!removed.Succeeded)
            {
                errors.AddRange(removed.Errors.Select(x => x.Description));
                return true;
            }

            var added = await _users.AddPasswordAsync(user, newPassword);
            if (!added.Succeeded) errors.AddRange(added.Errors.Select(x => x.Description));
            return true;
        }

        // errors filled = refused (yourself, the last Admin). InUse = has history, deactivate instead.
        public async Task<DeleteResult> DeleteAsync(int employeeId, List<string> errors)
        {
            var e = _employees.Find(employeeId);
            if (e == null) return DeleteResult.NotFound;

            if (e.EmployeeId == _session.EmployeeId)
            {
                errors.Add("You can't delete your own account.");
                return DeleteResult.NotFound;
            }
            CheckLastAdmin(e, Role.Staff, false, errors);
            if (errors.Count > 0) return DeleteResult.NotFound;

            if (_employees.HasHistory(employeeId)) return DeleteResult.InUse;

            string identityId = e.IdentityUserId;
            _employees.Remove(e);

            // The login goes too (its link to the agency is removed with it)
            var user = await _users.FindByIdAsync(identityId);
            if (user != null) await _users.DeleteAsync(user);
            return DeleteResult.Deleted;
        }

        // The plan allows a number of active users
        private void CheckUserLimit(List<string> errors)
        {
            var subscription = _master.CompanySubscriptions
                .AsNoTracking()
                .Include(s => s.Plan)
                .Where(s => s.CompanyId == _session.CompanyId && s.Status == SubscriptionStatus.Active)
                .OrderByDescending(s => s.StartDate)
                .FirstOrDefault();

            if (subscription?.Plan != null && _employees.CountActive() >= subscription.Plan.MaxUsers)
                errors.Add("Your " + subscription.Plan.Name + " plan allows up to " + subscription.Plan.MaxUsers + " active users.");
        }

        private void CheckBranch(int? branchId, List<string> errors)
        {
            if (branchId != null && _employees.FindBranch(branchId.Value) == null)
                errors.Add("Select a valid branch.");
        }

        // An Admin can't lock themselves out, and the agency always keeps one active Admin
        private void CheckLastAdmin(Employee e, Role newRole, bool newActive, List<string> errors)
        {
            bool leavingAdmin = e.Role == Role.Admin && e.IsActive && (newRole != Role.Admin || !newActive);
            if (!leavingAdmin) return;

            if (e.EmployeeId == _session.EmployeeId)
                errors.Add("You can't deactivate or demote yourself.");
            else if (!_employees.AnotherActiveAdmin(e.EmployeeId))
                errors.Add("There must be at least one active Admin.");
        }

        private static string? Clean(string? s)
        {
            return string.IsNullOrWhiteSpace(s) ? null : s.Trim();
        }

        // Saved the way the agency's country writes it ("+63 932 342 1028"). UserRules has already checked it.
        private string? Phone(string? raw)
        {
            return PhoneFormats.TryNormalize(_session.CountryCode, raw ?? "", out var formatted, out _) && formatted.Length > 0
                ? formatted
                : null;
        }

        private static UserDto ToDto(Employee e, string username)
        {
            return new UserDto
            {
                EmployeeId = e.EmployeeId,
                Username = username,
                FullName = e.FullName,
                Email = e.Email,
                MobileNumber = e.MobileNumber,
                Role = e.Role,
                StaffType = e.StaffType,
                BranchId = e.BranchId,
                BranchName = e.Branch?.Name,
                IsActive = e.IsActive
            };
        }
    }
}