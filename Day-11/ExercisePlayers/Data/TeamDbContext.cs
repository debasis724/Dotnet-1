using ExercisePlayers.Models;
using Microsoft.EntityFrameworkCore;

namespace ExercisePlayers.Data
{
    public class TeamDbContext : DbContext
    {
        public TeamDbContext(DbContextOptions<TeamDbContext> options) : base(options)
        {
            
        }
        public DbSet<Teams> Teams { get; set; }
    }
}
