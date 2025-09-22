using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace Web_353501_Baskin.UI.Areas.Admin.Pages.Items
{
    public class DetailsModel(IProductService productService) : PageModel
    {
        private readonly IProductService _productService = productService;

        public Item Item { get; set; } = new();

        public async Task<IActionResult> OnGetAsync(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var response = await _productService.GetProductByIdAsync(id.Value);

            if (!response.IsSuccessful || response.Data == null)
            {
                return NotFound();
            }

            Item = response.Data;
            return Page();
        }
    }
}
