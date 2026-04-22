using Microsoft.EntityFrameworkCore;
using ekart.Models;
//code connection to database  
namespace ekart.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
        {
        }

        public DbSet<UserProfile> Users { get; set; }
    }
}