using Authentication.Bearer_Token.Data;
using Authentication.Bearer_Token.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Authentication.Bearer_Token.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class ProductController : ControllerBase
    {
        [HttpGet]
        public IActionResult GetProducts()
        {
            return Ok(FakeDatabase.Products);
        }

        [HttpPost]
        [Authorize(Roles = "Admin")]
        public IActionResult CreateProduct([FromBody] Product product)
        {
            FakeDatabase.Products.Add(product);
            return Ok("Product added.");
        }

        [HttpDelete("{id}")]
        [Authorize(Roles = "Admin")]
        public IActionResult DeleteProduct(int id)
        {
            var product = FakeDatabase.Products.FirstOrDefault(p => p.Id == id);
            if (product == null) return NotFound();
            FakeDatabase.Products.Remove(product);
            return Ok("Product deleted.");
        }
    }
}
