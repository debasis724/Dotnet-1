using Microsoft.AspNetCore.Mvc;
using PlayerAPI.Models;

namespace PlayerAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class PlayersController : ControllerBase
    {
        private readonly IPlayersRepo _repo;
        public PlayersController(IPlayersRepo repo)
        {
            _repo = repo;
        }

        [HttpGet]
        public async Task<IActionResult> GetAllPlayers()
        {
            var players = await _repo.GetAllPlayers();
            return Ok(players);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetPlayerById(int id)
        {
            var player = await _repo.GetPlayerById(id);
            if (player == null)
            {
                return NotFound();
            }
            return Ok(player);
        }

        [HttpPost]
        public IActionResult AddPlayer([FromBody] Player player)
        {
            _repo.AddPlayer(player);
            return CreatedAtAction(nameof(GetPlayerById), new { id = player.Id }, player);
        }

        [HttpPut("{id}")]
        public IActionResult UpdatePlayer(int id, [FromBody] Player player)
        {
            if (id != player.Id)
            {
                return BadRequest();
            }
            _repo.UpdatePlayer(player);
            return NoContent();
        }

        [HttpDelete("{id}")]
        public IActionResult DeletePlayer(int id)
        {
            var player = _repo.GetPlayerById(id).Result;
            if (player == null)
            {
                return NotFound();
            }
            _repo.DeletePlayer(player);
            return NoContent();
        }
    }
}