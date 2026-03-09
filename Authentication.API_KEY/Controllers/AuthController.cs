using Authentication.API_KEY.Models;
using Microsoft.AspNetCore.Mvc;

namespace Authentication.API_KEY.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AuthController : ControllerBase
    {
        [HttpPost("login")]
        public IActionResult Login([FromBody] LoginRequest request)
        {
            // Simple login simulation
            if (request.Username == "admin" && request.Password == "password")
            {
                return Ok(new { ApiKey = "my-secret-api-key-1" });
            }
            return Unauthorized();
        }
    }
}
