using WebAppDapperEx.Dtos;
using WebAppDapperEx.Models;

namespace WebAppDapperEx.Repos
{
    public interface ITeamRepo
    {
        public Task<IEnumerable<Team>> GetAllTeams();
        public Task<Team> GetTeam(int id);
        public Task<Team> GetTeamByName(string name);
        public Task<Team> CreateTeam(TeamDto team);
        public Task UpdateTeam(int id, TeamDto team);
        public Task DeleteTeam(int id);
        public Task<Team> GetTeamById(int id);
    }
}
