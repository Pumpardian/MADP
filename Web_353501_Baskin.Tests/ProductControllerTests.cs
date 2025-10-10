using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Configuration;
using NSubstitute;
using Web_353501_Baskin.Domain.Entities;
using Web_353501_Baskin.Domain.Models;
using Web_353501_Baskin.UI.Controllers;
using Web_353501_Baskin.UI.Services.CategoryService;
using Web_353501_Baskin.UI.Services.ProductService;

namespace Web_353501_Baskin.Tests
{
    public class ProductControllerTests
    {
        private readonly IProductService _productService = Substitute.For<IProductService>();
        private readonly ICategoryService _categoryService = Substitute.For<ICategoryService>();

        private ProductController CreateController()
        {
            return new ProductController(_categoryService, _productService);
        }

        [Fact]
        public async Task Index_ReturnsNotFound_WhenCategoriesNotLoaded()
        {
            var controller = CreateController();
            _categoryService.GetCategoryListAsync().Returns(Task.FromResult(ResponseData<List<Category>>.Error("Error receiving category list")));

            var result = await controller.Index(null);

            var notFoundResult = Assert.IsType<NotFoundObjectResult>(result);
            Assert.Equal("Error receiving category list", notFoundResult.Value);
        }
        [Fact]
        public async Task Index_ReturnsNotFound_WhenItemsNotLoaded()
        {
            var controller = CreateController();
            var category = "TestCategory";
            _categoryService.GetCategoryListAsync().Returns(Task.FromResult(ResponseData<List<Category>>.Success([new() { Name = "TestCategory", NormalizedName = "TESTCATEGORY" }])));
            _productService.GetProductListAsync(category, 1).Returns(Task.FromResult(ResponseData<ListModel<Item>>.Error("Error receiving items")));

            var result = await controller.Index(category);

            var notFoundResult = Assert.IsType<NotFoundObjectResult>(result);
            Assert.Equal("Error receiving items", notFoundResult.Value);
        }
        [Fact]
        public async Task Index_PopulatesViewDataWithCategories_WhenCategoriesAreSuccessfullyLoaded()
        {
            var controller = CreateController();
            var httpContext = new DefaultHttpContext();
            controller.ControllerContext = new ControllerContext()
            {
                HttpContext = httpContext
            };
            httpContext.Request.Headers["X-Requested-With"] = "";

            var expectedCategories = new List<Category> {
                new() { Name = "CPUs", NormalizedName = "cpus" },
                new() { Name = "GPUs", NormalizedName = "gpus" }
            };
            _categoryService.GetCategoryListAsync().Returns(Task.FromResult(ResponseData<List<Category>>.Success(expectedCategories)));
            _productService.GetProductListAsync(null, 1).Returns(Task.FromResult(ResponseData<ListModel<Item>>.Success(new ListModel<Item>())));

            var result = await controller.Index(null);

            var viewResult = Assert.IsType<ViewResult>(result);
            Assert.NotNull(viewResult.ViewData["Categories"]);
            var categoriesInViewData = viewResult.ViewData["Categories"] as List<Category>;
            Assert.Equal(expectedCategories, categoriesInViewData);
        }
        [Fact]
        public async Task Index_SetsCurrentCategoryToAll_WhenCategoryIsNull()
        {
            var controller = CreateController();
            var httpContext = new DefaultHttpContext();
            controller.ControllerContext = new ControllerContext()
            {
                HttpContext = httpContext
            };

            _categoryService.GetCategoryListAsync().Returns(Task.FromResult(ResponseData<List<Category>>.Success(new List<Category>())));
            _productService.GetProductListAsync(null, 1).Returns(Task.FromResult(ResponseData<ListModel<Item>>.Success(new ListModel<Item>())));

            var result = await controller.Index(null);

            var viewResult = Assert.IsType<ViewResult>(result);
            Assert.Equal("All items", viewResult.ViewData["CurrentCategory"]);
        }
        [Fact]
        public async Task Index_SetsCurrentCategoryCorrectly_WhenCategoryIsSpecified()
        {
            var controller = CreateController();
            var httpContext = new DefaultHttpContext();
            controller.ControllerContext = new ControllerContext()
            {
                HttpContext = httpContext
            };

            string category = "graphics-cards";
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
            _categoryService.GetCategoryListAsync().Returns(Task.FromResult(ResponseData<List<Category>>.Success(categories)));
            _productService.GetProductListAsync(category, 1).Returns(Task.FromResult(ResponseData<ListModel<Item>>.Success(new ListModel<Item>())));

            var result = await controller.Index(category);

            var viewResult = Assert.IsType<ViewResult>(result);
            Assert.Equal("Graphics cards", viewResult.ViewData["CurrentCategory"]);
        }
        [Fact]
        public async Task Index_ReturnsViewWithItemListModel_WhenDataIsSuccessfullyLoaded()
        {
            var controller = CreateController();
            var httpContext = new DefaultHttpContext();
            controller.ControllerContext = new ControllerContext
            {
                HttpContext = httpContext
            };

            string category = "graphics-cards";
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
            var expectedItems = new ListModel<Item>
            {
                Items = [new(), new(), new()],
                CurrentPage = 1,
                TotalPages = 2
            };

            _categoryService.GetCategoryListAsync().Returns(Task.FromResult(ResponseData<List<Category>>.Success(categories)));
            _productService.GetProductListAsync(category, 1).Returns(Task.FromResult(ResponseData<ListModel<Item>>.Success(expectedItems)));

            var result = await controller.Index(category);

            var viewResult = Assert.IsType<ViewResult>(result);
            var model = Assert.IsType<ListModel<Item>>(viewResult.Model);
            Assert.Equal(expectedItems, model);
        }
    }
}
