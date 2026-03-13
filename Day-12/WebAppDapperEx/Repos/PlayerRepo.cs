using Dapper;
using System.Data;
using WebAppDapperEx.Data;
using WebAppDapperEx.Dtos;
using WebAppDapperEx.Models;

namespace WebAppDapperEx.Repos
{
    public class PlayerRepo : IPlayerRepo
    {
        private readonly DapperContext _context;

        public PlayerRepo(DapperContext context)
        {
            _context = context;
        }

        public async Task<Player> CreatePlayer(PlayerDto Player)
        {
            var query = "insert into Player(PName,PRole, PAvg, PTeam) values(@name,@role,@avg,@team) "
        + "select cast(Scope_Identity() as int)";
            var parameters = new DynamicParameters();

            parameters.Add("@name", Player.PName);
            parameters.Add("@role", Player.PRole);
            parameters.Add("@avg", Player.PAvg);
            parameters.Add("@team", Player.PTeam);

            using (var con = _context.CreateConnection())
            {
                var Playerid = await con.QuerySingleAsync<int>(query, parameters);
                var createdPlayer = new Player
                {
                    Id = Playerid,
                    PName = Player.PName,
                    PRole = Player.PRole,
                    PAvg = Player.PAvg,
                    PTeam = Player.PTeam
                };

                return createdPlayer;
            }
        }

        public async Task DeletePlayer(int id)
        {
            var query = "delete from Player where Id = @id";
            var parameters = new DynamicParameters();
            parameters.Add("@id", id);
            using (var con = _context.CreateConnection())
            {
                await con.ExecuteAsync(query, parameters);
            }
        }

        public async Task<IEnumerable<Player>> GetAllPlayers()
        {
            var query = "select * from Player";
            using (var con = _context.CreateConnection())
            {
                var Players = await con.QueryAsync<Player>(query);
                return Players.ToList();
            }
        }

        public async Task<Player> GetPlayer(int id)
        {
            var query = "select * from Player where Id = @id";
            using (var con = _context.CreateConnection())
            {
                var Player = await con.QuerySingleOrDefaultAsync<Player>(query, new { id });
                return Player;
            }
        }

        public async Task<Player> GetPlayerById(int id)
        {
            var query = "usp_ShowPlayer";
            var parameters = new DynamicParameters();
            parameters.Add("@id", id, DbType.Int32, ParameterDirection.Input);
            using (var connection = _context.CreateConnection())
            {
                var Player = await connection.QuerySingleAsync<Player>(query, parameters, commandType: CommandType.StoredProcedure);
                return Player;
            }

        }

        public async Task<Player> GetPlayerByName(string name)
        {
            var query = "select * from Player where PName = @name";
            using (var con = _context.CreateConnection())
            {
                var Player = await con.QuerySingleOrDefaultAsync<Player>(query, new { name });
                return Player;
            }
        }

        public async Task UpdatePlayer(int id, PlayerDto Player)
        {
            var query = "update Player set PName = @name, PRole = @role, PAvg = @avg,PTeam = @team where Id = @id";
            var parameters = new DynamicParameters();
            parameters.Add("@id", id);
            parameters.Add("@name", Player.PName);
            parameters.Add("@role", Player.PRole);
            parameters.Add("@avg", Player.PAvg);
            parameters.Add("@team", Player.PTeam);
            using (var con = _context.CreateConnection())
            {
                await con.ExecuteAsync(query, parameters);
            }
        }
    }
}
