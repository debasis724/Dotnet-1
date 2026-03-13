using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using WebApiEfCodeFirst.Models;

namespace WebApiEfCodeFirst.Data
{
    public class CustomersDbContext : DbContext
    {
        public CustomersDbContext (DbContextOptions<CustomersDbContext> options)
            : base(options)
        {
        }

        public DbSet<WebApiEfCodeFirst.Models.Customer> Customer { get; set; } = default!;
    }
}
