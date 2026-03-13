using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using TeamInfoServer.Models;
using TeamInfoServer.Repos;

namespace TeamInfoServer.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class TeamsController : ControllerBase
    {
        private readonly ITeamsRepos _repo;

        public TeamsController(ITeamsRepos repo)
        {
            _repo = repo;
        }
        [HttpGet]
        public async Task<ActionResult<IEnumerable<Team>>> Get()
        {
            return Ok(await _repo.GetAll());
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<Team>> Get(int id)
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
        public async Task<ActionResult<Team>> Post(Team team)
        {
            await _repo.Add(team);
            return CreatedAtAction(nameof(Get), new { id = team.Id }, team);
        }

        [HttpPut("{id}")]
        public async Task<ActionResult<Team>> Put(int id, Team team)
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
