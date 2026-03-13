using TeamInfoServer.Models;

namespace TeamInfoServer.Repos
{
    public interface ITeamsRepos
    {
        Task<IEnumerable<Team>> GetAll();
        Task<Team> GetById(int id);
        Task Add(Team team);
        Task Update(Team team);
        Task DeleteById(int id);
    }
}
