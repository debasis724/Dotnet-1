using Microsoft.EntityFrameworkCore;
using ApiEfRepoEx.Models;

namespace ApiEfRepoEx.Data
{
    public class CustomerDbContext : DbContext 
    {
        public CustomerDbContext(DbContextOptions<CustomerDbContext> options) : base(options) {}
        public DbSet<Customers> Customers { get; set; }
    }
}
