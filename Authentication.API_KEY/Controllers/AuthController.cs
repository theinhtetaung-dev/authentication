using Authentication.API_KEY.Data;
using Authentication.API_KEY.Models;
using Microsoft.AspNetCore.Mvc;

namespace Authentication.API_KEY.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AuthController : ControllerBase
    {
        [HttpPost("login")]
        public IActionResult Login([FromBody] LoginRequestModel request)
        {
            User LoginUser = FakeDatabase.Users.FirstOrDefault(x => x.Username == request.Username 
            && x.Password == request.Password)!;
            if (LoginUser != null)
            {
                return Ok(new { ApiKey = "my-secret-api-key-1" });
            }
            return Unauthorized();
        }
    }
}
