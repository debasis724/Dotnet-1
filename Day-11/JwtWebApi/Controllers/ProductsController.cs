using JwtWebApi.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace JwtWebApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class ProductsController : ControllerBase
    {
        List<Product> products = new List<Product>()
        {
            new Product(){ Id = 1, Name = "Herbal Shampoo", Price = 100.92},
            new Product(){ Id = 2, Name = "Redmi Note 9", Price = 200.92},
            new Product(){ Id = 3, Name = "One Plus 13R", Price = 300.92},
        };
        [HttpGet]
        public ActionResult<IEnumerable<Product>> Get()
        {
            return Ok(products);
        }
        [HttpGet("id")]
        public ActionResult<Product> GetById(int id)
        {
            var product = products.FirstOrDefault(x => x.Id == id);
            if(product == null)
            {
                return NotFound();
            }
            return Ok(product);
        }

        [HttpPost]
        public ActionResult<Product> Create(Product product)
        {
            products.Add(product);
            return CreatedAtAction(nameof(GetById), new { id = product.Id }, product);
        }
    }
}
