using Microsoft.EntityFrameworkCore;

namespace pluralsight_empty_temp.Models
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
        {
        }   

        public DbSet<Pie> Pies { get; set; }
    }
}
