using FullStackProject.Models;
using Microsoft.EntityFrameworkCore;

namespace FullStackProject.Data
{
    public class PassportsDbContext : DbContext
    {
        public PassportsDbContext(DbContextOptions<PassportsDbContext> options) : base(options)
        {

        }

        public virtual DbSet<Passport> Passports { get; set; }
    }
}
