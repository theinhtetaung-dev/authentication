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
        private readonly IUserService _userService;

        public AuthController(ITokenService tokenService, IUserService userService)
        {
            _tokenService = tokenService;
            _userService = userService;
        }

        [HttpPost("login")]
        public IActionResult Login([FromBody] LoginModel login)
        {
            var user = _userService.Authenticate(login.Username, login.Password);

            if (user != null)
            {
                var response = _tokenService.CreateToken(user);
                return Ok(response);
            }

            return Unauthorized("Invalid username or password");
        }
    }
}
