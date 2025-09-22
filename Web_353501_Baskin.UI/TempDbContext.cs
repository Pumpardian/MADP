using Microsoft.EntityFrameworkCore;

namespace Web_353501_Baskin.UI
{
    public class TempDbContext : DbContext
    {
        public DbSet<Item> Items { get; set; }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            base.OnConfiguring(optionsBuilder);
            optionsBuilder.UseSqlite("");
        }
    }
}
