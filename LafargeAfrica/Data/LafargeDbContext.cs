using LafargeAfrica.Models;
using Microsoft.EntityFrameworkCore;

namespace LafargeAfrica.Data
{
    public class LafargeDbContext : DbContext
    {
        public LafargeDbContext(DbContextOptions<LafargeDbContext> options) : base(options)
        {
        }

        // Define your DbSets here
        public DbSet<User> Users { get; set; }
    }
}
