using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using MoviesAppServer.Models;
using MoviesAppServer.Repos;
using System.Numerics;

namespace MoviesAppServer.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class MoviesController : ControllerBase
    {
        private readonly IMoviesRepo _repo;
        public MoviesController(IMoviesRepo repo)
        {
            _repo = repo;
        }

        [HttpGet]
        public async Task<IActionResult> GetAllMovies()
        {
            var movies = await _repo.GetAllMovies();
            return Ok(movies);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetMovieById(int id)
        {
            var movie = await _repo.GetMovieById(id);
            if (movie == null)
            {
                return NotFound();
            }
            return Ok(movie);
        }

        [HttpPost]
        public IActionResult AddMovie([FromBody] Movie movie)
        {
            _repo.AddMovie(movie);
            return CreatedAtAction(nameof(GetMovieById), new { id = movie.MId }, movie);
        }

        [HttpPut("{id}")]
        public IActionResult UpdateMovie(int id, [FromBody] Movie movie)
        {
            if (id != movie.MId)
            {
                return BadRequest();
            }
            _repo.UpdateMovie(movie);
            return NoContent();
        }

        [HttpDelete("{id}")]
        public IActionResult DeleteMovie(int id)
        {
            var movie = _repo.GetMovieById(id).Result;
            if (movie == null)
            {
                return NotFound();
            }
            _repo.DeleteMovie(movie);
            return NoContent();
        }
    }
}
