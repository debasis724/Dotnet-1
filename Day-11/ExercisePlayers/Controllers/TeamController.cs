using ExercisePlayers.Models;
using ExercisePlayers.Repos;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace ExercisePlayers.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class TeamController : ControllerBase
    {
        private readonly ITeamRepo _repo;

        public TeamController(ITeamRepo repo)
        {
            _repo = repo;
        }
        [HttpGet]
        public async Task<ActionResult<Teams>> Get()
        {
            return Ok(await _repo.GetAll());
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<Teams>> GetById(int id)
        {
            var team = await _repo.GetById(id);
            if (team == null)
            {
                return NotFound();
            }
            else
            {
                return Ok(team);
            }
        }

        [HttpPost]
        public async Task<ActionResult<Teams>> Post(Teams team)
        {
            await _repo.Add(team);
            return CreatedAtAction(nameof(Get), new { id = team.Id }, team);
        }

        [HttpPut("{id}")]
        public async Task<ActionResult<Teams>> Put(int id, Teams team)
        {
            if (id != team.Id)
            {
                return BadRequest();
            }
            await _repo.Update(team);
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
