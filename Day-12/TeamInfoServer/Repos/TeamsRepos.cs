using Microsoft.EntityFrameworkCore;
using TeamInfoServer.Data;
using TeamInfoServer.Models;

namespace TeamInfoServer.Repos
{
    public class TeamsRepos : ITeamsRepos
    {
        private readonly TeamDbContext _context;

        public TeamsRepos(TeamDbContext context)
        {
            _context = context;
        }
        public async Task Add(Team team)
        {
            await _context.Teams.AddAsync(team);
            await _context.SaveChangesAsync();
        }

        public async Task DeleteById(int id)
        {
            var pp = await _context.Teams.FindAsync(id);
            if (pp != null)
            {
                _context.Teams.Remove(pp);
                await _context.SaveChangesAsync();
            }
        }

        public async Task<IEnumerable<Team>> GetAll()
        {
            return await _context.Teams.ToListAsync<Team>();
        }

        public async Task<Team> GetById(int id)
        {

            return await _context.Teams.FindAsync(id);
        }

        public async Task Update(Team team)
        {
            _context.Teams.Update(team);
            await _context.SaveChangesAsync();
        }
    }
}
