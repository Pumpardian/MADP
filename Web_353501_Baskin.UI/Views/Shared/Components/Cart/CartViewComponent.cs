using Microsoft.AspNetCore.Mvc;

namespace Web_353501_Baskin.UI.Views.Shared.Components.Cart
{
    public class CartViewComponent : ViewComponent
    {
        public IViewComponentResult Invoke()
        {
            return View();
        }
    }
}
