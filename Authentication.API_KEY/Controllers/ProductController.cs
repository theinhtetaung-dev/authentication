using Authentication.API_KEY.Data;
using Microsoft.AspNetCore.Mvc;

namespace Authentication.API_KEY.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ProductController : ControllerBase
    {
        [HttpGet]
        public IActionResult GetProducts()
        {
            return Ok(FakeDatabase.Products);
        }
    }
}
