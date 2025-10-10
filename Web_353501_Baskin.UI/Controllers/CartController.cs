using Microsoft.AspNetCore.Mvc;

namespace Web_353501_Baskin.UI.Controllers
{
    public class CartController(IProductService productService, Cart cart) : Controller
    {
        private readonly IProductService _productService = productService;
        private readonly Cart _cart = cart;

        public async Task<IActionResult> Add(int id, string returnUrl)
        {
            var item = await _productService.GetProductByIdAsync(id);

            if (item != null && item.IsSuccessful && item.Data != null)
            {
                _cart.AddToCart(item.Data);
            }

            return Redirect(returnUrl);
        }

        public IActionResult Remove(int id, string returnUrl)
        {
            _cart.RemoveItems(id);
            return Redirect(returnUrl);
        }

        public IActionResult Clear(string returnUrl)
        {
            _cart.ClearAll();
            return Redirect(returnUrl);
        }

        public IActionResult Index()
        {
            return View(_cart);
        }
    }
}
