
using Microsoft.AspNetCore.Mvc;
using System.Collections.Generic;

namespace Web_353501_Baskin.UI.Services.ProductService
{
    public class MemoryProductService : IProductService
    {
        private readonly IConfiguration _config;
        private List<Category> _categories;
        private List<Item> _items;

        public MemoryProductService([FromServices] IConfiguration config, ICategoryService categoryService)
        {
            _config = config;
            _categories = categoryService.GetCategoryListAsync().Result.Data!;

            SetupData();
        }

        public void SetupData()
        {
            _items =
                [
                    new Item()
                    {
                        Id = 1,
                        Name = "I5 12400F",
                        Description = "Budget high performance CPU by Intel",
                        Price = 179.99,
                        Image = "../Images/i5-12400f.jpg",
                        Category = _categories.Find(c => c.NormalizedName == "processors")
                    },
                    new Item()
                    {
                        Id = 2,
                        Name = "R5 5600X",
                        Description = "Budget high performance CPU by AMD",
                        Price = 185.99,
                        Image = "../Images/r5-5600x.jpg",
                        Category = _categories.Find(c => c.NormalizedName == "processors")
                    },
                    new Item()
                    {
                        Id = 3,
                        Name = "I5 12500",
                        Description = "Budget high performance CPU by Intel with graphics",
                        Price = 189.99,
                        Image = "../Images/i5-12500.jpg",
                        Category = _categories.Find(c => c.NormalizedName == "processors")
                    },
                    new Item()
                    {
                        Id = 4,
                        Name = "R5 5600",
                        Description = "Budget high performance CPU by AMD standard version",
                        Price = 165.99,
                        Image = "../Images/r5-5600.jpg",
                        Category = _categories.Find(c => c.NormalizedName == "processors")
                    },
                ];
        }

        public async Task<ResponseData<Item>> CreateProductAsync(Item item, IFormFile? formFile)
        {
            throw new NotImplementedException();
        }

        public async Task DeleteProductAsync(int id)
        {
            throw new NotImplementedException();
        }

        public async Task<ResponseData<Item>> GetProductByIdAsync(int id)
        {
            throw new NotImplementedException();
        }

        public async Task<ResponseData<ListModel<Item>>> GetProductListAsync(string? categoryNormalizedName, int pageNumber = 1)
        {
            var filteredByCategory = _items.Where(i => categoryNormalizedName == null || (i.Category != null && i?.Category?.NormalizedName == categoryNormalizedName));
            
            int itemsPerPage = _config.GetValue<int>("PageSettings:ItemsPerPage");
            int itemsCount = filteredByCategory.Count();
            int pageCount = (int)Math.Ceiling((double)itemsCount / itemsPerPage);

            var filtered = filteredByCategory.Skip((pageNumber - 1) * itemsPerPage).Take(itemsPerPage);

            var list = new ListModel<Item>() { Items = [.. filtered], CurrentPage = pageNumber, TotalPages = pageCount };
            return await Task.FromResult(ResponseData<ListModel<Item>>.Success(list));
        }

        public async Task UpdateProductAsync(int id, Item item, IFormFile? formFile)
        {
            throw new NotImplementedException();
        }
    }
}
