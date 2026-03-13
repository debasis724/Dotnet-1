using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using WebAppDapperEx.Dtos;
using WebAppDapperEx.Repos;

namespace WebAppDapperEx.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class PlayersController : ControllerBase
    {
        private readonly IPlayerRepo _repo;

        public PlayersController(IPlayerRepo repo)
        {
            _repo = repo;
        }
        [HttpGet]
        public async Task<IActionResult> Get()
        {
            var Players = await _repo.GetAllPlayers();
            return Ok(Players);
        }

        //[HttpGet("{id:int}")]
        //public async Task<IActionResult> GetPlayer(int id)
        //{
        //    var Player = await _repo.GetPlayer(id);
        //    if (Player == null)
        //    {
        //        return NotFound();
        //    }
        //    return Ok(Player);
        //}

        [HttpGet("{name}")]
        public async Task<IActionResult> GetPlayerByName(string name)
        {
            var PlayerByName = await _repo.GetPlayerByName(name);
            if (PlayerByName == null)
            {
                return NotFound();
            }
            return Ok(PlayerByName);
        }

        [HttpPost]
        public async Task<IActionResult> CreatePlayer(PlayerDto PlayerDto)
        {
            try
            {
                var Player = await _repo.CreatePlayer(PlayerDto);
                return CreatedAtAction(nameof(GetPlayerById), new { id = Player.Id }, Player);
            }
            catch (Exception ex)
            {
                return StatusCode(500, ex.Message);
            }
        }
        [HttpPut]
        public async Task<IActionResult> UpdatePlayer(int id, PlayerDto Playerdto)
        {
            try
            {
                var searchPlayer = await _repo.GetPlayer(id);
                if (searchPlayer == null)
                {
                    return NotFound();
                }
                await _repo.UpdatePlayer(id, Playerdto);
                return NoContent();
            }
            catch (Exception ex)
            {
                return StatusCode(500, ex.Message);
            }
        }
        [HttpDelete]
        public async Task<IActionResult> DeletePlayer(int id)
        {
            try
            {
                var searchPlayer = await _repo.GetPlayer(id);
                if (searchPlayer == null)
                {
                    return NotFound();
                }
                await _repo.DeletePlayer(id);
                return NoContent();
            }
            catch (Exception ex)
            {
                return StatusCode(500, ex.Message);
            }
        }
        [HttpGet("{id:int}")]
        public async Task<IActionResult> GetPlayerById(int id)
        {
            var Player = await _repo.GetPlayerById(id);
            if (Player == null)
            {
                return NotFound();
            }
            return Ok(Player);
        }
    }
}
