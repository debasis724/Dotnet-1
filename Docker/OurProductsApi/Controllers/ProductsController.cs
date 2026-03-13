using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using OurProductsApi.Models;

namespace OurProductsApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ProductsController : ControllerBase
    {
        static List<Product> products = new List<Product>()
        {
            new Product(){Id = 1, Name = "OnePlus 13", Company = "OnePlus", Price = 63000 },
            new Product(){Id = 2, Name = "Redmi Note 9", Company = "Redmi", Price = 14000 },
            new Product(){Id = 3, Name = "Oppo Reno", Company = "Oppo", Price = 20000 },
        };

        [HttpGet]
        public IActionResult GetProducts()
        {
            return Ok(products);
        }
        [HttpGet("{id}")]
        public IActionResult GetProduct(int id)
        {
            Product product = products.SingleOrDefault(x => x.Id == id);
            if(product == null)
            {
                return NotFound();
            }
            return Ok(product);
        }

        [HttpPost]
        public IActionResult CreateProduct(Product product)
        {
            if(product == null)
            {
                return BadRequest();
            }
            else
            {
                products.Add(product);
                return Ok(product);
            }
        }

        [HttpPut("{id}")]
        public IActionResult UpdateProduct(int id, Product product)
        {
            var extProduct = products.SingleOrDefault(p => p.Id == id);
            if (extProduct == null)
            {
                return NotFound();
            }
            else
            {
                extProduct.Name = product.Name;
                extProduct.Company = product.Company;
                extProduct.Price = product.Price;
                return NoContent();
            }
        }

        [HttpDelete]
        public IActionResult DeleteProduct(int id)
        {
            Product product = products.SingleOrDefault(x => x.Id == id);
            if (product == null)
            {
                return NotFound();
            }
            else
            {
                products.Remove(product);
                return NoContent();
            }
        }
    }
}
