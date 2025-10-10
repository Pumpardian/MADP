using Microsoft.AspNetCore.Mvc;
using Web_353501_Baskin.UI.Extensions;
using Web_353501_Baskin.UI.Services.CartService;

namespace Web_353501_Baskin.UI.Views.Shared.Components.Cart
{
    public class CartViewComponent : ViewComponent
    {
        public IViewComponentResult Invoke()
        {
            var cart = HttpContext.Session.Get<SessionCart>("cart");
            return View(cart);
        }
    }
}
