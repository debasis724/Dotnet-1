using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using WebApiPlayers.Models;

namespace WebApiPlayers.Data
{
    public class PlayersDbContext : DbContext
    {
        public PlayersDbContext (DbContextOptions<PlayersDbContext> options)
            : base(options)
        {
        }

        public DbSet<WebApiPlayers.Models.Players> Players { get; set; } = default!;
    }
}
