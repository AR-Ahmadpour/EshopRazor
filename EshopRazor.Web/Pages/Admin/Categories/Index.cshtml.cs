using Microsoft.AspNetCore.Mvc.RazorPages;
using EshopRazor.Application.Interfaces;
using EshopRazor.Domain.Entities;

namespace EshopRazor.Web.Areas.Admin.Pages.Categories
{
    public class IndexModel : PageModel
    {
        private readonly ICategoryService _categoryService;

        public IndexModel(ICategoryService categoryService)
        {
            _categoryService = categoryService;
        }

        public List<Category> Categories { get; set; } = new();

        public async Task OnGet()
        {
            Categories = await _categoryService.GetAllAsync();
        }
    }
}
