using Microsoft.AspNetCore.Mvc;
using Web_353501_Baskin.UI.Extensions;

namespace Web_353501_Baskin.UI.Controllers
{
    [Route("Catalog")]
    public class ProductController(ICategoryService categoryService, IProductService productService) : Controller
    {
        ICategoryService _categoryService = categoryService;
        IProductService _productService = productService;

        [Route("")]
        [Route("{category?}")]
        public async Task<IActionResult> Index(string? category, int pageNumber = 1)
        {
            var categoryResponse = await _categoryService.GetCategoryListAsync();
            if (!categoryResponse.IsSuccessful)
            {
                return NotFound(categoryResponse.ErrorMessage);
            }

            var currentCategory = category;
            if (string.IsNullOrEmpty(currentCategory))
            {
                currentCategory = "All items";
            }
            else
            {
                var selectedCategory = categoryResponse.Data!.FirstOrDefault(c => c.NormalizedName == currentCategory);
                currentCategory = selectedCategory?.Name ?? "All items";
            }

            var productResponse = await _productService.GetProductListAsync(category, pageNumber);
            if (!productResponse.IsSuccessful)
            {
                return NotFound(productResponse.ErrorMessage);
            }

            ViewData["currentCategory"] = currentCategory;
            ViewBag.Categories = categoryResponse.Data;
            ViewBag.CurrentPage = pageNumber;
            ViewBag.TotalPages = productResponse.Data!.TotalPages;

            if (Request.IsAjaxRequest())
            {
                return PartialView("_ProductListPartial", productResponse.Data);
            }

            return View(productResponse.Data);
        }
    }
}
