
namespace Web_353501_Baskin.UI.Services.CategoryService
{
    public class MemoryCategoryService : ICategoryService
    {
        public async Task<ResponseData<List<Category>>> GetCategoryListAsync()
        {
            var categories = new List<Category>
            {
                new() { Id = 1, Name = "Processors", NormalizedName = "processors"},
                new() { Id = 2, Name = "Graphics cards", NormalizedName = "graphics-cards"},
                new() { Id = 3, Name = "RAM", NormalizedName = "ram"},
                new() { Id = 4, Name = "SSDs", NormalizedName = "ssds"},
                new() { Id = 5, Name = "HDDs", NormalizedName = "hdds"},
                new() { Id = 6, Name = "PSUs", NormalizedName = "psu"},
                new() { Id = 7, Name = "Motherboards", NormalizedName = "motherboards"},
                new() { Id = 8, Name = "Cooling Systems", NormalizedName = "cooling-systems"},
                new() { Id = 9, Name = "Cases", NormalizedName = "cases"},
            };
            var result = ResponseData<List<Category>>.Success(categories);

            return await Task.FromResult(result);
        }
    }
}
