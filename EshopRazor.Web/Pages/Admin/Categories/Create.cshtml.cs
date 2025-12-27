using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using EshopRazor.Domain.Entities;
using EshopRazor.Application.Interfaces;

namespace EshopRazor.Web.Areas.Admin.Pages.Categories
{
    public class CreateModel : PageModel
    {
        private readonly ICategoryService _categoryService;

        [BindProperty]
        public Category Category { get; set; } = new();

        public CreateModel(ICategoryService categoryService)
        {
            _categoryService = categoryService;
        }

        public void OnGet() { }

        public async Task<IActionResult> OnPost()
        {
            if (!ModelState.IsValid)
                return Page();

            await _categoryService.AddAsync(Category);
            return RedirectToPage("Index");
        }
    }
}
