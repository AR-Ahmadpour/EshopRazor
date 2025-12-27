using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using EshopRazor.Application.Interfaces;
using EshopRazor.Domain.Entities;

namespace EshopRazor.Web.Pages.Admin.Products
{
    public class GalleryModel : PageModel
    {
        private readonly IProductService _productService;
        private readonly IWebHostEnvironment _env;

        public GalleryModel(IProductService productService, IWebHostEnvironment env)
        {
            _productService = productService;
            _env = env;
        }

        public Product? Product { get; set; }
        public List<ProductImage> Images { get; set; } = new();

        [BindProperty]
        public List<IFormFile> UploadImages { get; set; } = new();

        public async Task<IActionResult> OnGet(int productId)
        {
            Product = await _productService.GetByIdAsync(productId);
            if (Product == null) return NotFound();
            Images = Product.ProductImages;
            return Page();
        }

        public async Task<IActionResult> OnPostAdd(int productId)
        {
            Product = await _productService.GetByIdAsync(productId);
            if (Product == null) return NotFound();

            var folder = Path.Combine(_env.WebRootPath ?? "wwwroot", "uploads", "products", productId.ToString());
            Directory.CreateDirectory(folder);

            if (UploadImages != null)
            {
                foreach (var f in UploadImages)
                {
                    var fileName = Guid.NewGuid().ToString("N") + Path.GetExtension(f.FileName);
                    var physical = Path.Combine(folder, fileName);
                    using var fs = System.IO.File.Create(physical);
                    await f.CopyToAsync(fs);

                    await _productService.AddImageAsync(productId, $"/uploads/products/{productId}/{fileName}");
                }
            }

            return RedirectToPage(new { id = productId });
        }

        public async Task<IActionResult> OnPostDelete(int id, int productId)
        {
            var p = await _productService.GetByIdAsync(productId);
            if (p == null) return NotFound();

            var img = p.ProductImages.FirstOrDefault(x => x.Id == id);
            if (img != null)
            {
                var physical = Path.Combine(_env.WebRootPath ?? "wwwroot", img.ImageUrl.TrimStart('/'));
                if (System.IO.File.Exists(physical)) System.IO.File.Delete(physical);
                await _productService.DeleteImageAsync(id);
            }

            return RedirectToPage(new { id = productId });
        }
    }
}
