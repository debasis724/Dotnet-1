using Microsoft.AspNetCore.Http.HttpResults;
using PlayerAPI.Models;

namespace PlayerAPI.Repos
{
    public class PlayersRepo : IPlayersRepo
    {
        private static List<Player> players = new List<Player>
        {
            new Player {Id = 1, Name = "vicky", Avg = 20.92, Team = "CSK"},
            new Player {Id = 2, Name = "Raja", Avg = 22.92, Team = "MI"},
            new Player {Id = 3, Name = "Papun", Avg = 21.92, Team = "RR"},
            new Player {Id = 4, Name = "Pintu", Avg = 24.92, Team = "RCB"},
        };
        public async Task AddPlayer(Player player)
        {
            players.Add(player);
            await Task.CompletedTask;
        }

        public async Task DeletePlayer(Player player)
        {
            players.Remove(player);
            await Task.CompletedTask;
        }

        public async Task<IEnumerable<Player>> GetAllPlayers()
        {
            return await Task.FromResult(players.ToList());
        }

        public async Task<Player> GetPlayerById(int id)
        {
            var player = players.SingleOrDefault(p => p.Id == id);
            return await Task.FromResult(player);
        }

        public async Task UpdatePlayer(Player player)
        {
            Player extPlayer = players.SingleOrDefault(p => p.Id == player.Id);
            extPlayer.Name = player.Name;
            extPlayer.Avg = player.Avg;
            extPlayer.Team = player.Team;
            await Task.CompletedTask;
        }
    }
}