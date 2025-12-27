using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.Rendering;
using EshopRazor.Application.Interfaces;
using EshopRazor.Domain.Entities;
using System.IO;
using System.Threading.Tasks;
using System.Linq;

namespace EshopRazor.Web.Pages.Admin.Products
{
    public class EditModel : PageModel
    {
        private readonly IProductService _productService;
        private readonly ICategoryService _categoryService;
        private readonly IWebHostEnvironment _env;

        public EditModel(IProductService productService, ICategoryService categoryService, IWebHostEnvironment env)
        {
            _productService = productService;
            _categoryService = categoryService;
            _env = env;
        }

        [BindProperty]
        public Product Product { get; set; } = new();

        [BindProperty]
        public IFormFile? ImageFile { get; set; }

        public List<SelectListItem> CategorySelectList { get; set; } = new();

        [BindProperty]
        public bool RemoveImage { get; set; } = false;

        public async Task<IActionResult> OnGet(int id)
        {
            var p = await _productService.GetByIdAsync(id);
            if (p == null) return NotFound();

            Product = p;

            // ساخت SelectListItem ها
            var cats = await _categoryService.GetAllAsync();
            CategorySelectList = cats
                .Select(c => new SelectListItem { Value = c.Id.ToString(), Text = c.Name })
                .ToList();

            var selected = CategorySelectList.FirstOrDefault(x => x.Value == Product.CategoryId.ToString());
            if (selected != null) selected.Selected = true;

            return Page();
        }


        public async Task<IActionResult> OnPost()
        {
            var cats = await _category_service_GetAllAsync();
            CategorySelectList = cats.Select(c => new SelectListItem(c.Name, c.Id.ToString())).ToList();

            if (!ModelState.IsValid) return Page();

            var existing = await _productService.GetByIdAsync(Product.Id);
            if (existing == null) return NotFound();

            var uploadsFolder = Path.Combine(_env.WebRootPath ?? "wwwroot", "uploads", "products", Product.Id.ToString());
            Directory.CreateDirectory(uploadsFolder);

            //string? finalFile = existing.ImageUrl;

            //if (RemoveImage && !string.IsNullOrEmpty(existing.ImageUrl))
            //{
            //    var oldPath = Path.Combine(_env.WebRootPath ?? "wwwroot", existing.ImageUrl.TrimStart('/'));
            //    if (System.IO.File.Exists(oldPath)) System.IO.File.Delete(oldPath);
            //    finalFile = null;
            //}
            //// --- مدیریت تغییر تصویر ---
            //if (ImageFile != null)
            //{
            //    // حذف تصویر قبلی در صورت وجود
            //    if (!string.IsNullOrEmpty(Product.ImageUrl))
            //    {
            //        var oldPath = Path.Combine(_env.WebRootPath, Product.ImageUrl.TrimStart('/'));
            //        if (System.IO.File.Exists(oldPath))
            //            System.IO.File.Delete(oldPath);
            //    }

            //    // ذخیره تصویر جدید
            //    var fileName = $"{Guid.NewGuid()}{Path.GetExtension(ImageFile.FileName)}";
            //    var folder = Path.Combine(_env.WebRootPath, "uploads");
            //    if (!Directory.Exists(folder)) Directory.CreateDirectory(folder);

            //    var savePath = Path.Combine(folder, fileName);
            //    using (var stream = new FileStream(savePath, FileMode.Create))
            //    {
            //        await ImageFile.CopyToAsync(stream);
            //    }

            //    Product.ImageUrl = $"/uploads/{fileName}";
            //}

            //await _productService.UpdateAsync(Product);
            return RedirectToPage("Index");
        }

        private async Task<List<EshopRazor.Domain.Entities.Category>> _category_service_GetAllAsync() => await _categoryService.GetAllAsync();

    }
}
