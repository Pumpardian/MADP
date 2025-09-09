using Microsoft.EntityFrameworkCore;
using Web_353501_Baskin.Domain.Entities;

namespace Web_353501_Baskin.API.Data
{
    public class AppDbContext(DbContextOptions options) : DbContext(options)
    {
        public DbSet<Item> Items { get; set; }
        public DbSet<Category> Categories { get; set; }
    }
}
