using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using EshopRazor.Domain.Entities;
using EshopRazor.Application.Interfaces;
using EshopRazor.Infrastructure;

namespace EshopRazor.Application.Services
{
    public class ProductService : IProductService
    {
        private readonly ApplicationDbContext _db;
        public ProductService(ApplicationDbContext db) => _db = db;

        // افزودن محصول
        public async Task AddAsync(Product p)
        {
            _db.Products.Add(p);
            await _db.SaveChangesAsync();
        }

        // حذف محصول
        public async Task DeleteAsync(int id)
        {
            var product = await _db.Products.FindAsync(id);
            if (product != null)
            {
                _db.Products.Remove(product);
                await _db.SaveChangesAsync();
            }
        }

        // گرفتن همه محصولات با Category
        public async Task<List<Product>> GetAllAsync()
        {
            return await _db.Products
                .Include(p => p.Category)
                .ToListAsync();
        }

        // گرفتن محصول بر اساس Id
        public async Task<Product?> GetByIdAsync(int id)
        {
            return await _db.Products
                .Include(p => p.Reviews)
                .Include(p => p.Category)
                .FirstOrDefaultAsync(p => p.Id == id);
        }

        // محصولات جشنواره
        public async Task<List<Product>> GetFestivalProductsAsync(int take = 5)
        {
            return await _db.Products
                .Include(p => p.ProductImages)
                .Where(p => p.IsFestival && p.IsPublished)
                .OrderByDescending(p => p.CreatedAt)
                .Take(take)
                .ToListAsync();
        }

        // محصولات پرفروش (براساس تعداد Review به عنوان نمونه)
        public async Task<List<Product>> GetTopSellingProductsAsync(int take = 6)
        {
            return await _db.Products
                .Include(p => p.Reviews)
                .OrderByDescending(p => p.Reviews.Count)
                .Take(take)
                .ToListAsync();
        }

        // بروزرسانی محصول
        public async Task UpdateAsync(Product p)
        {
            _db.Products.Update(p);
            await _db.SaveChangesAsync();
        }


        public async Task AddImageAsync(int productId, string imageUrl)
        {
            var img = new ProductImage { ProductId = productId, ImageUrl = imageUrl };
            _db.ProductImages.Add(img);
            await _db.SaveChangesAsync();
        }


        public async Task  DeleteImageAsync(int id)
        {
            var productimage = await _db.ProductImages.FindAsync(id);
            if (productimage != null)
            {
                _db.ProductImages.Remove(productimage);
                await _db.SaveChangesAsync();
            }
        }

        
    }
}
