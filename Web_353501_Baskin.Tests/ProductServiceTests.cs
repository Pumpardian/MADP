using Microsoft.EntityFrameworkCore;
using Web_353501_Baskin.API.Data;
using Web_353501_Baskin.API.Use_Cases;
using Web_353501_Baskin.Domain.Entities;

namespace Web_353501_Baskin.Tests
{
    public class ProductServiceTests
    {
        private AppDbContext CreateInMemoryDbContext()
        {
            var options = new DbContextOptionsBuilder<AppDbContext>()
                .UseInMemoryDatabase(databaseName: Guid.NewGuid().ToString())
                .Options;

            var context = new AppDbContext(options);
            return context;
        }

        [Fact]
        public async Task GetProductListAsync_ReturnsFirstPageWithThreeItemsAndCalculatesTotalPagesCorrectly()
        {
            var context = CreateInMemoryDbContext();

            var categories = new List<Category>
            {
                new() { Id = 1, Name = "Processors", NormalizedName = "processors"},
                new() { Id = 2, Name = "Graphics cards", NormalizedName = "graphics-cards"},
                new() { Id = 3, Name = "RAM", NormalizedName = "ram"},
            };

            await context.Categories.AddRangeAsync(categories);
            await context.SaveChangesAsync();

            context.Items.AddRange(
                new() { Name = "Item 1", Description = "Description 1", Price = 200, Category = categories[0] },
                new() { Name = "Item 2", Description = "Description 2", Price = 210, Category = categories[1] },
                new() { Name = "Item 3", Description = "Description 3", Price = 220, Category = categories[1] },
                new() { Name = "Item 4", Description = "Description 4", Price = 230, Category = categories[2] },
                new() { Name = "Item 5", Description = "Description 5", Price = 240, Category = categories[0] },
                new() { Name = "Item 6", Description = "Description 6", Price = 250, Category = categories[1] }
            );

            await context.SaveChangesAsync();

            var request = new GetListOfItems(null);
            var handler = new GetListOfItemsHandler(context);
            var result = await handler.Handle(request, CancellationToken.None);

            Assert.True(result.IsSuccessful);
            Assert.NotNull(result.Data);
            Assert.Equal(3, result.Data.Items.Count);

            int totalPages = (int)Math.Ceiling(6 / (double)3);
            Assert.Equal(totalPages, result.Data.TotalPages);
        }

        [Fact]
        public async Task GetProductListAsync_ReturnsCorrectPage_WhenSpecificPageIsRequested()
        {
            var context = CreateInMemoryDbContext();

            var categories = new List<Category>
            {                
                new() { Id = 1, Name = "Processors", NormalizedName = "processors"}
            };

            await context.Categories.AddRangeAsync(categories);
            await context.SaveChangesAsync();

            context.Items.AddRange(
                new() { Name = "Item 1", Description = "Description 1", Price = 200, Category = categories[0] },
                new() { Name = "Item 2", Description = "Description 2", Price = 210, Category = categories[0] },
                new() { Name = "Item 3", Description = "Description 3", Price = 220, Category = categories[0] },
                new() { Name = "Item 4", Description = "Description 4", Price = 230, Category = categories[0] },
                new() { Name = "Item 5", Description = "Description 5", Price = 240, Category = categories[0] },
                new() { Name = "Item 6", Description = "Description 6", Price = 250, Category = categories[0] }
            );

            await context.SaveChangesAsync();

            int requestedPageNo = 2;
            int pageSize = 3;

            var request = new GetListOfItems(null, requestedPageNo, pageSize);
            var handler = new GetListOfItemsHandler(context);
            var result = await handler.Handle(request, CancellationToken.None);

            Assert.True(result.IsSuccessful);
            Assert.NotNull(result.Data);
            Assert.Equal(3, result.Data.Items.Count);
            Assert.Equal(requestedPageNo, result.Data.CurrentPage);

            Assert.Contains(result.Data.Items, m => m.Name == "Item 4");
            Assert.Contains(result.Data.Items, m => m.Name == "Item 5");
            Assert.Contains(result.Data.Items, m => m.Name == "Item 6");
        }

        [Fact]
        public async Task GetProductListAsync_FiltersItemsByCategoryCorrectly()
        {
            var context = CreateInMemoryDbContext();

            var categories = new List<Category>
            {
                new() { Id = 1, Name = "Processors", NormalizedName = "processors"},
                new() { Id = 2, Name = "Graphics cards", NormalizedName = "graphics-cards"},
            };

            await context.Categories.AddRangeAsync(categories);
            await context.SaveChangesAsync();

            context.Items.AddRange(
                new() { Name = "Item 1", Description = "Description 1", Price = 200, Category = categories[0] },
                new() { Name = "Item 2", Description = "Description 2", Price = 210, Category = categories[0] },
                new() { Name = "Item 3", Description = "Description 3", Price = 220, Category = categories[1] },
                new() { Name = "Item 4", Description = "Description 4", Price = 230, Category = categories[1] },
                new() { Name = "Item 5", Description = "Description 5", Price = 240, Category = categories[1] }
            );

            await context.SaveChangesAsync();

            string categoryNormalizedName = "graphics-cards".ToLower();

            var request = new GetListOfItems(categoryNormalizedName);
            var handler = new GetListOfItemsHandler(context);
            var result = await handler.Handle(request, CancellationToken.None);

            Assert.True(result.IsSuccessful);
            Assert.NotNull(result.Data);
            Assert.Equal(3, result.Data.Items.Count);

            Assert.Equal(1, result.Data.CurrentPage);
            Assert.Equal(1, result.Data.TotalPages);


            foreach (var item in result.Data.Items)
            {
                Assert.Equal("Graphics cards", item.Category.Name);
            }
        }

        [Fact]
        public async Task GetProductListAsync_DoesNotAllowPageSizeGreaterThanMaxPageSize()
        {
            var context = CreateInMemoryDbContext();

            var categories = new List<Category>
            {
                new() { Id = 1, Name = "Processors", NormalizedName = "processors"}
            };

            await context.Categories.AddRangeAsync(categories);
            await context.SaveChangesAsync();

            for (int i = 1; i <= 25; i++)
            {
                context.Items.Add(new() { Name = $"Item {i}", Description = $"Description {i}", Price = 200 + 10 * i, Category = categories[0] });
            }

            await context.SaveChangesAsync();

            int requestedPageSize = 50;
            int maxPageSize = 20;

            var request = new GetListOfItems(null, 1, requestedPageSize);
            var handler = new GetListOfItemsHandler(context);
            var result = await handler.Handle(request, CancellationToken.None);

            Assert.True(result.IsSuccessful);
            Assert.NotNull(result.Data);
            Assert.Equal(maxPageSize, result.Data.Items.Count);
            Assert.Equal(1, result.Data.CurrentPage);
        }
        [Fact]
        public async Task GetProductListAsync_ReturnsError_WhenPageNumberExceedsTotalPages()
        {
            var context = CreateInMemoryDbContext();

            var categories = new List<Category>
            {
                new() { Id = 1, Name = "Processors", NormalizedName = "processors"}
            };

            await context.Categories.AddRangeAsync(categories);
            await context.SaveChangesAsync();

            for (int i = 1; i <= 5; i++)
            {
                context.Items.Add(new() { Name = $"Item {i}", Description = $"Description {i}", Price = 200 + 10 * i, Category = categories[0] });
            }

            await context.SaveChangesAsync();

            int requestedPageNo = 3;
            int pageSize = 3;

            var request = new GetListOfItems(null, requestedPageNo, pageSize);
            var handler = new GetListOfItemsHandler(context);
            var result = await handler.Handle(request, CancellationToken.None);

            Assert.False(result.IsSuccessful);
            Assert.Equal("No such page", result.ErrorMessage);
        }
    }
}
