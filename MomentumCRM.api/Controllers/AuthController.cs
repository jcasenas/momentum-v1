using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using MomentumCRM.api.services;
using MomentumCRM.domain.dtos;

namespace MomentumCRM.api.Controllers
{
    [ApiController]
    [Route("api/auth")]
    public class AuthController : ControllerBase
    {
        private readonly AuthService _auth;
        private readonly TokenService _tokens;

        public AuthController(AuthService auth, TokenService tokens)
        {
            _auth = auth;
            _tokens = tokens;
        }

        // POST api/auth/login
        [HttpPost("login")]
        [AllowAnonymous]
        public async Task<ActionResult<LoginResponse>> Login(LoginRequest request)
        {
            var result = await _auth.LoginAsync(request.Username, request.Password);
            if (result.Success && result.Session != null)
                result.Token = _tokens.Create(result.Session);
            return result;
        }
    }
}