using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using WebAppDapperEx.Dtos;
using WebAppDapperEx.Models;
using WebAppDapperEx.Repos;

namespace WebAppDapperEx.Controllers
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
        public async Task<IActionResult> Get()
        {
            var teams = await _repo.GetAllTeams();
            return Ok(teams);
        }

        //[HttpGet("{id:int}")]
        //public async Task<IActionResult> GetTeam(int id)
        //{
        //    var team = await _repo.GetTeam(id);
        //    if (team == null)
        //    {
        //        return NotFound();
        //    }
        //    return Ok(team);
        //}

        [HttpGet("{name}")]
        public async Task<IActionResult> GetTeamByName(string name)
        {
            var teamByName = await _repo.GetTeamByName(name);
            if (teamByName == null)
            {
                return NotFound();
            }
            return Ok(teamByName);
        }

        [HttpPost]
        public async Task<IActionResult> CreateTeam(TeamDto teamDto)
        {
            try
            {
                var team = await _repo.CreateTeam(teamDto);
                return CreatedAtAction(nameof(GetTeamById), new { id = team.Id }, team);
            }
            catch (Exception ex)
            {
                return StatusCode(500, ex.Message);
            }
        }
        [HttpPut]
        public async Task<IActionResult> UpdateTeam(int id, TeamDto teamdto)
        {
            try
            {
                var searchTeam = await _repo.GetTeam(id);
                if(searchTeam == null)
                {
                    return NotFound();
                }
                await _repo.UpdateTeam(id, teamdto);
                return NoContent();
            }
            catch (Exception ex)
            {
                return StatusCode(500, ex.Message);
            }
        }
        [HttpDelete]
        public async Task<IActionResult> DeleteTeam(int id)
        {
            try
            {
                var searchTeam = await _repo.GetTeam(id);
                if (searchTeam == null)
                {
                    return NotFound();
                }
                await _repo.DeleteTeam(id);
                return NoContent();
            }
            catch (Exception ex)
            {
                return StatusCode(500, ex.Message);
            }
        }
        [HttpGet("{id:int}")]
        public async Task<IActionResult> GetTeamById(int id)
        {
            var team = await _repo.GetTeamById(id);
            if (team == null)
            {
                return NotFound();
            }
            return Ok(team);
        }
    }
}
