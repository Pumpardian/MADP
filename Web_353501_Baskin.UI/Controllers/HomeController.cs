using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Web_353501_Baskin.UI.Models;

namespace Web_353501_Baskin.UI.Controllers
{
    public class HomeController : Controller
    {
        public IActionResult Index()
        {
            ViewData["LabTitle"] = "LabWork 2";

            var items = new List<ListDemo>
            {
                new() { Id = 1, Name = "Item 1" },
                new() { Id = 2, Name = "Item 2" },
                new() { Id = 3, Name = "Item 3" },
            };
            ViewBag.ListItems = new SelectList(items, "Id", "Name");

            return View();
        }
    }
}
