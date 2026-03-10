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

        public AuthController(ITokenService tokenService)
        {
            _tokenService = tokenService;
        }

        [HttpPost("login")]
        public IActionResult Login([FromBody] LoginRequestModel request)
        {
            var user = FakeDatabase.Users.FirstOrDefault(x => x.Username == request.Username && x.Password == request.Password);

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
            if (FakeDatabase.Users.Any(x => x.Username == user.Username))
            {
                return BadRequest("User already exists.");
            }

            // In a real app, you would hash the password here
            user.Role = "User"; // Default role
            FakeDatabase.AddUser(user);

            return Ok("User registered successfully.");
        }
    }
}
