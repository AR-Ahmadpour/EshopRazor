using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.Rendering;
using EshopRazor.Application.Interfaces;
using EshopRazor.Domain.Entities;

namespace EshopRazor.Web.Pages.Admin.Products
{
    public class IndexModel : PageModel
    {
        private readonly IProductService _productService;
        private readonly ICategoryService _categoryService;

        public IndexModel(IProductService productService, ICategoryService categoryService)
        {
            _productService = productService;
            _categoryService = categoryService;
        }

        public List<Product> Products { get; set; } = new();
        public List<SelectListItem> CategoryList { get; set; } = new();

        [BindProperty(SupportsGet = true)]
        public string? Search { get; set; }

        [BindProperty(SupportsGet = true)]
        public int? CategoryId { get; set; }

        [BindProperty(SupportsGet = true)]
        public bool? IsActive { get; set; }

        [BindProperty(SupportsGet = true)]
        public bool? FestivalOnly { get; set; }

        public async Task OnGet()
        {
            var list = await _productService.GetAllAsync();

            if (!string.IsNullOrWhiteSpace(Search))
                list = list.Where(p => p.Title.Contains(Search)).ToList();

            if (CategoryId != null)
                list = list.Where(p => p.CategoryId == CategoryId).ToList();

            if (IsActive != null)
                list = list.Where(p => p.IsActive == IsActive).ToList();

            if (FestivalOnly == true)
                list = list.Where(p => p.IsFestival).ToList();

            Products = list;

            var cats = await _categoryService.GetAllAsync();
            CategoryList = cats
                .Select(c => new SelectListItem(c.Name, c.Id.ToString()))
                .ToList();
        }


    }
}
