using FullStackProject.Models;
using FullStackProject.Repos;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace FullStackProject.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class PassportsController : ControllerBase
    {
        private readonly IPassportRepo _repo;

        public PassportsController(IPassportRepo repo)
        {
            _repo = repo;
        }
        [HttpGet]
        public async Task<ActionResult<IEnumerable<Passport>>> Get()
        {
            return Ok(await _repo.GetAll());
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<Passport>> Get(int id)
        {
            var passport = await _repo.GetById(id);
            if(passport == null)
            {
                return NotFound();
            }
            else
            {
                return Ok(passport);
            }
        }

        [HttpPost]
        public async Task<ActionResult<Passport>> Post(Passport passport)
        {
            await _repo.Add(passport);
            return CreatedAtAction(nameof(Get), new { id = passport.PPid }, passport);
        }

        [HttpPut("{id}")]
        public async Task<ActionResult<Passport>> Put(int id, Passport passport)
        {
            if(id != passport.PPid)
            {
                return BadRequest();
            }
            await _repo.Update(passport);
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
