using ExercisePlayers.Data;
using ExercisePlayers.Models;
using Microsoft.EntityFrameworkCore;

namespace ExercisePlayers.Repos
{
    public class TeamRepo : ITeamRepo
    {
        private readonly TeamDbContext _context;

        public TeamRepo(TeamDbContext context)
        {
            _context = context;
        }
        public async Task Add(Teams team)
        {
            await _context.Teams.AddAsync(team);
            await _context.SaveChangesAsync();
        }

        public async Task DeleteById(int id)
        {
            Teams customer = await _context.Teams.FindAsync(id);
            if (customer != null)
            {
                _context.Teams.Remove(customer);
                await _context.SaveChangesAsync();
            }
        }

        public async Task<IEnumerable<Teams>> GetAll()
        {
            return await _context.Teams.ToListAsync();
        }

        public async Task<Teams> GetById(int id)
        {
            return await _context.Teams.FindAsync(id);
        }

        public async Task Update(Teams team)
        {
            _context.Teams.Update(team);
            await _context.SaveChangesAsync();
        }
    }
}
