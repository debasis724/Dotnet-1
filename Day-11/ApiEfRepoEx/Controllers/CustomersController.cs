using ApiEfRepoEx.Models;
using ApiEfRepoEx.Repos;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace ApiEfRepoEx.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CustomersController : ControllerBase
    {
        private readonly ICustomerRepo _repo;

        public CustomersController(ICustomerRepo repo)
        {
            _repo = repo;
        }
        [HttpGet]
        public async Task<ActionResult<Customers>> Get()
        {
            return Ok(await _repo.GetAll());
        }
        
        [HttpGet("{id}")]
        public async Task<ActionResult<Customers>> GetById(int id)
        {
            var cust = await _repo.GetById(id);
            if(cust == null)
            {
                return NotFound();
            }
            else
            {
                return Ok(cust);
            }
        }
        
        [HttpPost]
        public async Task<ActionResult<Customers>> Post(Customers customer)
        {
            await _repo.Add(customer);
            return CreatedAtAction(nameof(Get), new { id = customer.Id }, customer);
        }

        [HttpPut("{id}")]
        public async Task<ActionResult<Customers>> Put(int id, Customers customers)
        {
            if(id != customers.Id)
            {
                return BadRequest();
            }
            await _repo.Update(customers);
            return NoContent();
        }

        [HttpDelete("{id}")]
        public async Task<ActionResult> Delete(int id)
        {
            await _repo.DeleteById(id);
            return NoContent();
        }
    }
}
