using WebAppDapperEx.Dtos;
using WebAppDapperEx.Models;

namespace WebAppDapperEx.Repos
{
    public interface IPlayerRepo
    {
        public Task<IEnumerable<Player>> GetAllPlayers();
        public Task<Player> GetPlayer(int id);
        public Task<Player> GetPlayerByName(string name);
        public Task<Player> CreatePlayer(PlayerDto Player);
        public Task UpdatePlayer(int id, PlayerDto Player);
        public Task DeletePlayer(int id);
        public Task<Player> GetPlayerById(int id);
    }
}
