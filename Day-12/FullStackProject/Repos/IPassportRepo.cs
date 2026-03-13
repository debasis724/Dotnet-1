using FullStackProject.Models;

namespace FullStackProject.Repos
{
    public interface IPassportRepo
    {
        Task<IEnumerable<Passport>> GetAll();
        Task<Passport> GetById(int id);
        Task Add(Passport passport);
        Task Update(Passport passport);
        Task DeleteById(int id);
    }
}
