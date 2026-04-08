using Microsoft.EntityFrameworkCore;
using AwsAspNetApp.Models;

namespace AwsAspNetApp.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options)
            : base(options) { }

        public DbSet<User> Users { get; set; }
    }
}
