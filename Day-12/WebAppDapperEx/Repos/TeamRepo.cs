using Dapper;
using System.Data;
using WebAppDapperEx.Data;
using WebAppDapperEx.Dtos;
using WebAppDapperEx.Models;

namespace WebAppDapperEx.Repos
{
    public class TeamRepo : ITeamRepo
    {
        private readonly DapperContext _context;

        public TeamRepo(DapperContext context)
        {
            _context = context;
        }

        public async Task<Team> CreateTeam(TeamDto team)
        {
            var query = "insert into Team(TName,TSlogan) values(@name,@slogan) "
        + "select cast(Scope_Identity() as int)";
            var parameters = new DynamicParameters();

            parameters.Add("@name", team.TName);
            parameters.Add("@slogan", team.TSlogan);

            using (var con = _context.CreateConnection())
            {
                var teamid = await con.QuerySingleAsync<int>(query, parameters);
                var createdTeam = new Team
                {
                    Id = teamid,
                    TName = team.TName,
                    TSlogan = team.TSlogan
                };

                return createdTeam;
            }
        }

        public async Task DeleteTeam(int id)
        {
            var query = "delete from Team where Id = @id";
            var parameters = new DynamicParameters();
            parameters.Add("@id", id);
            using (var con = _context.CreateConnection())
            {
                await con.ExecuteAsync(query, parameters);
            }
        }

        public async Task<IEnumerable<Team>> GetAllTeams()
        {
            var query = "select * from Team";
            using(var con = _context.CreateConnection())
            {
                var teams = await con.QueryAsync<Team>(query);
                return teams.ToList();
            }
        }

        public async Task<Team> GetTeam(int id)
        {
            var query = "select * from Team where Id = @id";
            using (var con = _context.CreateConnection())
            {
                var team = await con.QuerySingleOrDefaultAsync<Team>(query, new { id });
                return team;
            }
        }

        public async Task<Team> GetTeamById(int id)
        {
            var query = "usp_ShowTeams";
            var parameters = new DynamicParameters();
            parameters.Add("@id", id, DbType.Int32, ParameterDirection.Input);
            using(var connection = _context.CreateConnection())
            {
                var team = await connection.QuerySingleAsync<Team>(query, parameters, commandType: CommandType.StoredProcedure);
                return team;
            }

        }

        public async Task<Team> GetTeamByName(string name)
        {
            var query = "select * from Team where TName = @name";
            using (var con = _context.CreateConnection())
            {
                var team = await con.QuerySingleOrDefaultAsync<Team>(query, new { name });
                return team;
            }
        }

        public async Task UpdateTeam(int id, TeamDto team)
        {
            var query = "update Team set TName = @name, TSLogan = @slogan where Id = @id";
            var parameters = new DynamicParameters();
            parameters.Add("@id", id);
            parameters.Add("@name", team.TName);
            parameters.Add("@slogan", team.TSlogan);
            using(var con = _context.CreateConnection())
            {
                await con.ExecuteAsync(query, parameters);
            }
        }
    }
}
