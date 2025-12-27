using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using EshopRazor.Application.Interfaces;
using EshopRazor.Domain.Entities;

namespace EshopRazor.Web.Pages.Admin.Products
{
    public class DeleteModel : PageModel
    {
        private readonly IProductService _productService;
        private readonly IWebHostEnvironment _env;

        public DeleteModel(IProductService productService, IWebHostEnvironment env)
        {
            _productService = productService;
            _env = env;
        }

        [BindProperty]
        public Product Product { get; set; } = new();

        public async Task<IActionResult> OnGet(int id)
        {
            var p = await _productService.GetByIdAsync(id);
            if (p == null) return NotFound();

            Product = p;
            return Page();
        }

        public async Task<IActionResult> OnPost(int id)
        {
            var p = await _productService.GetByIdAsync(id);
            if (p == null) return NotFound();

            // حذف تصویر
            if (p.ProductImages.Count>0)
            {

                var physical = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot"); //                 // Change to ProductImage     , p.ImageUrl.TrimStart('/'));
                if (System.IO.File.Exists(physical)) System.IO.File.Delete(physical);
            }

            await _productService.DeleteAsync(id);
            return RedirectToPage("Index");
        }
    }
}
