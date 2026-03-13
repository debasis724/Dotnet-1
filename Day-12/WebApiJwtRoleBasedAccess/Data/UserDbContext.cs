using Microsoft.EntityFrameworkCore;
using WebApiJwtRoleBasedAccess.Models;

namespace WebApiJwtRoleBasedAccess.Data
{
    public class UserDbContext : DbContext
    {
        public UserDbContext(DbContextOptions<UserDbContext> options) : base(options)
        {

        }
        public DbSet<User> Users { get; set; }
    }
}
