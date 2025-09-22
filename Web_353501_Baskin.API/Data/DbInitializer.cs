using Microsoft.AspNetCore.Http.Features;
using Microsoft.EntityFrameworkCore;
using Web_353501_Baskin.Domain.Entities;

namespace Web_353501_Baskin.API.Data
{
    public class DbInitializer
    {
        public static async Task SeedData(WebApplication app)
        {
            using var scope = app.Services.CreateScope();
            var context = scope.ServiceProvider.GetRequiredService<AppDbContext>();

            await context.Database.MigrateAsync();

            if (context.Categories.Any() || context.Items.Any())
            {
                return;
            }

            var baseUrl = app.Configuration.GetValue<string>("AppSettings:BaseUrl");

            var categories = new List<Category>
            {
                new() { Name = "Processors", NormalizedName = "processors"},
                new() { Name = "Graphics cards", NormalizedName = "graphics-cards"},
                new() { Name = "RAM", NormalizedName = "ram"},
                new() { Name = "SSDs", NormalizedName = "ssds"},
                new() { Name = "HDDs", NormalizedName = "hdds"},
                new() { Name = "PSUs", NormalizedName = "psu"},
                new() { Name = "Motherboards", NormalizedName = "motherboards"},
                new() { Name = "Cooling Systems", NormalizedName = "cooling-systems"},
                new() { Name = "Cases", NormalizedName = "cases"},
            };

            await context.Categories.AddRangeAsync(categories);
            await context.SaveChangesAsync();

            List<Item> items =
                [
                    new Item()
                    {
                        Name = "I5 12400F",
                        Description = "Budget high performance CPU by Intel",
                        Price = 179.99,
                        Image = $"{baseUrl}/Images/i5-12400f.jpg",
                        Category = categories.Find(c => c.NormalizedName == "processors")
                    },
                    new Item()
                    {
                        Name = "R5 5600X",
                        Description = "Budget high performance CPU by AMD",
                        Price = 185.99,
                        Image = $"{baseUrl}/Images/r5-5600x.jpg",
                        Category = categories.Find(c => c.NormalizedName == "processors")
                    },
                    new Item()
                    {
                        Name = "I5 12500",
                        Description = "Budget high performance CPU by Intel with integrated graphics",
                        Price = 189.99,
                        Image = $"{baseUrl}/Images/i5-12500.jpg",
                        Category = categories.Find(c => c.NormalizedName == "processors")
                    },
                    new Item()
                    {
                        Name = "R5 5600",
                        Description = "Budget high performance CPU by AMD standard version",
                        Price = 165.99,
                        Image = $"{baseUrl}/Images/r5-5600.jpg",
                        Category = categories.Find(c => c.NormalizedName == "processors")
                    },
                ];

            await context.AddRangeAsync(items);
            await context.SaveChangesAsync();
        }
    }
}
