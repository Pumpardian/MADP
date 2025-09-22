using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;

namespace Web_353501_Baskin.UI.Areas.Admin.Pages.Items
{
    public class DeleteModel(IProductService productService) : PageModel
    {
        private readonly IProductService _productService = productService;

        [BindProperty]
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

        public async Task<IActionResult> OnPostAsync(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            await _productService.DeleteProductAsync(id.Value);

            return RedirectToPage("./Index");
        }
    }
}
