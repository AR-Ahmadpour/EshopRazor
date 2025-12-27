using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using EshopRazor.Application.Interfaces;

namespace EshopRazor.Web.Areas.Admin.Pages.Categories
{
    public class DeleteModel : PageModel
    {
        private readonly ICategoryService _categoryService;

        [BindProperty]
        public int Id { get; set; }

        public DeleteModel(ICategoryService categoryService)
        {
            _categoryService = categoryService;
        }

        public void OnGet(int id)
        {
            Id = id;
        }

        public async Task<IActionResult> OnPost()
        {
            await _categoryService.DeleteAsync(Id);
            return RedirectToPage("Index");
        }
    }
}
