using Authentication.JWT_Auth.Models;
using Authentication.JWT_Auth.Services;
using Microsoft.AspNetCore.Mvc;

namespace Authentication.JWT_Auth.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AuthController : ControllerBase
    {
        private readonly ITokenService _tokenService;

        public AuthController(ITokenService tokenService)
        {
            _tokenService = tokenService;
        }

        [HttpPost("login")]
        public IActionResult Login([FromBody] LoginModel login)
        {
            // For demonstration purposes, we'll use a hardcoded user check.
            // In a real application, you would check against a database.
            if (login.Username == "admin" && login.Password == "password123")
            {
                var user = new User { Username = login.Username, Role = "Admin" };
                var response = _tokenService.CreateToken(user);
                return Ok(response);
            }

            return Unauthorized("Invalid username or password");
        }
    }
}
