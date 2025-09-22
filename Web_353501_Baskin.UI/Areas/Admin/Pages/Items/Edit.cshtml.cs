using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using System.Net.Http.Headers;

namespace Web_353501_Baskin.UI.Areas.Admin.Pages.Items
{
    public class EditModel(IProductService productService, ICategoryService categoryService, IHttpClientFactory httpClientFactory) : PageModel
    {
        private readonly IProductService _productService = productService;
        private readonly ICategoryService _categoryService = categoryService;
        private readonly IHttpClientFactory _httpClientFactory = httpClientFactory;

        [BindProperty]
        public Item Item { get; set; } = new();
        [BindProperty]
        public IFormFile? FormFile { get; set; }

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
            var categories = await _categoryService.GetCategoryListAsync();
            ViewData["CategoryId"] = new SelectList(categories.Data, "Id", "Name");

            return Page();
        }

        public async Task<IActionResult> OnPostAsync()
        {
            if (!ModelState.IsValid)
            {
                return Page();
            }

            //if (FormFile != null)
            //{
            //    if (!string.IsNullOrEmpty(Item.Image))
            //    {
            //        await DeleteImageFromApiAsync(Item.Image);
            //    }

            //    var imageUrl = await UploadImageToApiAsync(FormFile);
            //    if (string.IsNullOrEmpty(imageUrl))
            //    {
            //        ModelState.AddModelError("", "Unable to upload image");
            //        return Page();
            //    }

            //    Item.Image = imageUrl;
            //}

            await _productService.UpdateProductAsync(Item.Id, Item, FormFile);

            return RedirectToPage("./Index");
        }

        private async Task<string> UploadImageToApiAsync(IFormFile imageFile)
        {
            var client = _httpClientFactory.CreateClient();
            var apiUrl = "https://localhost:7002/api/files";

            using var content = new MultipartFormDataContent();
            using var fileStreamContent = new StreamContent(imageFile.OpenReadStream());
            fileStreamContent.Headers.ContentType = new MediaTypeHeaderValue(imageFile.ContentType);
            content.Add(fileStreamContent, "file", imageFile.FileName);

            var response = await client.PostAsync(apiUrl, content);

            if (response.IsSuccessStatusCode)
            {
                var imageUrl = await response.Content.ReadAsStringAsync();
                return imageUrl.Trim('"');
            }

            return "";
        }

        private async Task DeleteImageFromApiAsync(string imageUrl)
        {
            var client = _httpClientFactory.CreateClient();
            var apiUrl = "https://localhost:7002/api/files";

            var uri = new Uri(imageUrl);
            var fileName = Path.GetFileName(uri.LocalPath);

            var requestUri = $"{apiUrl}?fileName={fileName}";

            await client.DeleteAsync(requestUri);
        }
    }
}
