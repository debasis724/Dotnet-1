using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using ConAppEfCodeFirst.Models;

namespace ConAppEfCodeFirst.Data
{
    public class PlayerDbContext : DbContext
    {
        public PlayerDbContext (DbContextOptions<PlayerDbContext> options)
            : base(options)
        {
        }

        public DbSet<ConAppEfCodeFirst.Models.Player> Player { get; set; } = default!;
    }
}
