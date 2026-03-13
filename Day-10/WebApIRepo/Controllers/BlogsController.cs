using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System.Data;
using WebApIRepo.Models;
using WebApIRepo.Repos;

namespace WebApIRepo.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class BlogsController : ControllerBase
    {
        private readonly IBlogRepo _repo;
        public BlogsController(IBlogRepo repo)
        {
            _repo = repo;
        }
        [HttpGet]
        public IActionResult Get()
        {
            return Ok(_repo.GetAll());
        }

        [HttpGet("{id}")]
        public IActionResult GetById(int id)
        {
            var blog = _repo.GetById(id);
            if(blog != null)
            {
                return Ok(blog);
            }
            else
            {
                return NotFound();
            }
        }
        [HttpDelete("{id}")]
        public IActionResult Delete(int id)
        {
            var blog = _repo.GetById(id);
            if (blog != null)
            {
                _repo.Delete(id);
                return NoContent();
            }
            else
            {
                return NotFound();
            }
        }

        [HttpPost]
        public IActionResult Post(Blog blog)
        {
            _repo.Post(blog);
            return CreatedAtAction(nameof(Get), new { id = blog.Id }, blog);
        }

        [HttpPut]
        public IActionResult Update(int id, Blog blog)
        {
            var extBlog = _repo.GetById(id);
            if(_repo.GetById(id) != null)
            {
                if(extBlog.Id != id)
                {
                    return BadRequest();
                }
                else
                {
                    _repo.Put(id, blog);
                    return NoContent();
                }   
            }
            else
            {
                return BadRequest();
            }
        }
    }
}
