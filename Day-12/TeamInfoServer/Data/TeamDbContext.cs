using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using TeamInfoServer.Models;

namespace TeamInfoServer.Data
{
    public class TeamDbContext : DbContext
    {
        public TeamDbContext(DbContextOptions<TeamDbContext> options) : base(options)
        {
        }

        public virtual DbSet<Team> Teams { get; set; }
    }
}
