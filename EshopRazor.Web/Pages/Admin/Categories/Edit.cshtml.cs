using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using EshopRazor.Application.Interfaces;
using EshopRazor.Domain.Entities;

namespace EshopRazor.Web.Areas.Admin.Pages.Categories
{
    public class EditModel : PageModel
    {
        private readonly ICategoryService _categoryService;

        [BindProperty]
        public Category Category { get; set; }

        public EditModel(ICategoryService categoryService)
        {
            _categoryService = categoryService;
        }

        public async Task<IActionResult> OnGet(int id)
        {
            var cat = await _categoryService.GetByIdAsync(id);
            if (cat == null) return NotFound();

            Category = cat;
            return Page();
        }

        public async Task<IActionResult> OnPost()
        {
            if (!ModelState.IsValid)
                return Page();

            await _categoryService.UpdateAsync(Category);
            return RedirectToPage("Index");
        }
    }
}
