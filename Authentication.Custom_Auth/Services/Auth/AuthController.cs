using Authentication.Custom_Auth.Models;
using Microsoft.AspNetCore.Mvc;

namespace Authentication.Custom_Auth.Services.Auth
{
    [Route("api/[controller]")]
    [ApiController]
    public class AuthController : ControllerBase
    {
        private readonly IAuthService _authService;

        public AuthController(IAuthService authService)
        {
            _authService = authService;
        }

        [HttpPost("login")]
        public IActionResult Login([FromBody] LoginModel login)
        {
            var token = _authService.Login(login);
            if (token == null) return Unauthorized("Invalid username or password");

            return Ok(new { Token = token });
        }
    }
}
