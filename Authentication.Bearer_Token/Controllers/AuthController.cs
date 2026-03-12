using Authentication.Bearer_Token.Data;
using Authentication.Bearer_Token.Models;
using Authentication.Bearer_Token.Services;
using Microsoft.AspNetCore.Mvc;

namespace Authentication.Bearer_Token.Controllers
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
        public IActionResult Login([FromBody] LoginRequestModel request)
        {
            var user = _userService.Authenticate(request.Username, request.Password);

            if (user == null)
            {
                return Unauthorized();
            }

            var token = _tokenService.CreateToken(user);
            return Ok(new { Token = token });
        }

        [HttpPost("register")]
        public IActionResult Register([FromBody] User user)
        {
            user.Role = "User"; // Default role
            if (!_userService.Register(user))
            {
                return BadRequest("User already exists.");
            }

            return Ok("User registered successfully.");
        }
    }
}
