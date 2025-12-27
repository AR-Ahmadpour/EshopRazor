using EshopRazor.Application.Interfaces;
using EshopRazor.Application.Services;
using EshopRazor.Domain.Entities;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace EshopRazor.Web.Pages.Admin.Products
{
    public class CreateModel : PageModel
    {
        private readonly IProductService _productService;
        private readonly ICategoryService _categoryService;
        private readonly IWebHostEnvironment _env;

        public CreateModel(IProductService productService, ICategoryService categoryService, IWebHostEnvironment env)
        {
            _productService = productService;
            _categoryService = categoryService;
            _env = env;
        }

        [BindProperty]
        public Product Product { get; set; } = new();

        //public ProductVM Product { get; set; } = new();



        [BindProperty]
        public IFormFile? ImageFile { get; set; }

        public List<SelectListItem> CategorySelectList { get; set; } = new();
        //public List<Category> Categories { get; set; } = new();

        public async Task OnGet()
        {
            var cats = await _categoryService.GetAllAsync();
            CategorySelectList = cats.Select(c => new SelectListItem(c.Name, c.Id.ToString())).ToList();
        }

        public async Task<IActionResult> OnPost()
        {
            if (!ModelState.IsValid) { await OnGet(); return Page(); }

            if (ImageFile != null)
            {
                var folder = Path.Combine(_env.WebRootPath ?? "wwwroot", "uploads", "products", "tmp");
                Directory.CreateDirectory(folder);
                var fileName = Guid.NewGuid().ToString("N") + Path.GetExtension(ImageFile.FileName);
                var path = Path.Combine(folder, fileName);
                using var fs = System.IO.File.Create(path);
                await ImageFile.CopyToAsync(fs);
                //Product.ImageUrl = $"/uploads/products/tmp/{fileName}";   در تغییرات جدید تصاویر در لیستی از ProductImage
                // Change to ProductImage
            }

            await _productService.AddAsync(Product);
            return RedirectToPage("Index");
        }
    }
}
