using Microsoft.EntityFrameworkCore;

namespace SuperHeroAPI_DotNet8.Data
{
    public class DataContext : DbContext
    {
        public DataContext(DbContextOptions<DataContext> options) : base(options)
        {
            
        }

        public DbSet<Entities.SuperHero> SuperHeroes { get; set; }
    }
}