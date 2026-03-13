using WebApIRepo.Models;

namespace WebApIRepo.Repos
{
    public interface IBlogRepo
    {
        List<Blog> GetAll();
        Blog GetById(int id);
        int Delete(int id);
        Blog Post(Blog blog);
        void Put(int id, Blog blog);
    }
}
