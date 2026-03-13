using Microsoft.AspNetCore.Http.HttpResults;
using WebApIRepo.Models;

namespace WebApIRepo.Repos
{
    public class BlogRepo : IBlogRepo
    {
        private readonly static List<Blog> _blogs = Populate();
        private static List<Blog> Populate()
        {
            var result = new List<Blog>
            {
                new Blog()
                {
                    Id = 1,
                    Title = "Repository Pattern",
                    Description = "A Design Pattern that meditates data access and business logic",
                    LastUpdated = new DateTime()
                },
                new Blog()
                {
                    Id = 2,
                    Title = "Microservices",
                    Description = "Collection of multiple services",
                    LastUpdated = new DateTime()
                },
                new Blog()
                {
                    Id = 3,
                    Title = "Api Gateway",
                    Description = "Acts as reverse proxy",
                    LastUpdated = new DateTime(day:25, month:02, year:2025)
                },
                new Blog()
                {
                    Id = 4,
                    Title = "Docker",
                    Description = "To Conterize your app",
                    LastUpdated = new DateTime(day:25, month:01, year:2025)
                }
            };
            return result;
        }
        public int Delete(int id)
        {
            var delBlog = _blogs.SingleOrDefault(b => b.Id == id);
            if(delBlog != null)
            {
                _blogs.Remove(delBlog);
            }
            return id;
        }

        public List<Blog> GetAll()
        {
            return _blogs;
        }

        public Blog GetById(int id)
        {
            Blog blog = _blogs.FirstOrDefault(x => x.Id == id);
            return blog;
        }

        public Blog Post(Blog blog)
        {
            _blogs.Add(blog);
            return blog;
        }

        public void Put(int id, Blog blog)
        {
            Blog existingBlog = _blogs.SingleOrDefault(b => b.Id == id);
            if(existingBlog != null)
            {
                existingBlog.Title = blog.Title;
                existingBlog.Description = blog.Description;
                existingBlog.LastUpdated = blog.LastUpdated;
            }
        }
    }
}
