using ExercisePlayers.Models;

namespace ExercisePlayers.Repos
{
    public interface ITeamRepo
    {
        Task<IEnumerable<Teams>> GetAll();
        Task<Teams> GetById(int id);
        Task Add(Teams team);
        Task Update(Teams team);
        Task DeleteById(int id);
    }
}
