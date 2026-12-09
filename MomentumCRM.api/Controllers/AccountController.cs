using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using MomentumCRM.api.services;
using MomentumCRM.domain.dtos;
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

        // PUT api/account/password   body: { "currentPassword": "...", "newPassword": "..." }
        [HttpPut("password")]
        public async Task<IActionResult> ChangePassword(PasswordChangeRequest request)
        {
            var session = TokenService.ReadSession(User);

            var errors = new List<string>();
            if (string.IsNullOrEmpty(request.CurrentPassword)) errors.Add("Enter your current password.");
            errors.AddRange(UserRules.ValidatePassword(request.NewPassword));
            if (errors.Count == 0 && request.NewPassword == request.CurrentPassword) errors.Add("Choose a password different from the current one.");
            if (errors.Count > 0) return BadRequest(new ErrorResponse { Errors = errors });

            var user = await _users.FindByIdAsync(session.IdentityUserId);
            if (user == null) return NotFound();

            var result = await _users.ChangePasswordAsync(user, request.CurrentPassword, request.NewPassword);
            if (!result.Succeeded)
            {
                var problems = result.Errors
                    .Select(e => e.Code == "PasswordMismatch" ? "Your current password is not correct." : e.Description)
                    .ToList();
                return BadRequest(new ErrorResponse { Errors = problems });
            }
            return NoContent();
        }
    }
}