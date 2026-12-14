using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using MomentumCRM.api.services;
using MomentumCRM.domain.entities;
using MomentumCRM.domain.rules;

namespace MomentumCRM.api.Controllers
{
    // Any logged-in person, including the Super Admin, can change their own password
    [ApiController]
    [Authorize]
    [Route("api/account")]
    public class AccountController : ControllerBase
    {
        private readonly UserManager<IdentityUser> _users;

        public AccountController(UserManager<IdentityUser> users)
        {
            _users = users;
        }

        // PUT api/account/password   body: { "currentPassword": "...", "password": "..." }  (Password is the new one)
        [HttpPut("password")]
        public async Task<IActionResult> ChangePassword(Employee request)
        {
            var session = TokenService.ReadSession(User);

            var errors = new List<string>();
            if (string.IsNullOrEmpty(request.CurrentPassword)) errors.Add("Enter your current password.");
            errors.AddRange(UserRules.ValidatePassword(request.Password));
            if (errors.Count == 0 && request.Password == request.CurrentPassword) errors.Add("Choose a password different from the current one.");
            if (errors.Count > 0) return BadRequest(new { Errors = errors });

            var user = await _users.FindByIdAsync(session.IdentityUserId);
            if (user == null) return NotFound();

            var result = await _users.ChangePasswordAsync(user, request.CurrentPassword!, request.Password!);
            if (!result.Succeeded)
            {
                var problems = result.Errors
                    .Select(e => e.Code == "PasswordMismatch" ? "Your current password is not correct." : e.Description)
                    .ToList();
                return BadRequest(new { Errors = problems });
            }
            return NoContent();
        }
    }
}