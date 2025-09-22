using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;

namespace Web_353501_Baskin.UI.Areas.Admin.Pages.Items
{
    public class IndexModel(IProductService productService) : PageModel
    {
        private readonly IProductService _productService = productService;

        public IList<Item> Items { get;set; } = [];
        public int CurrentPage;
        public int TotalPages;

        public async Task OnGetAsync(int pageNumber = 1)
        {
            var response = await _productService.GetProductListAsync(null, pageNumber);
            if (response.IsSuccessful && response.Data != null)
            {
                Items = response.Data.Items;
                CurrentPage = response.Data.CurrentPage;
                TotalPages = response.Data.TotalPages;
            }
            else
            {
                Items = [];
            }    
        }
    }
}
