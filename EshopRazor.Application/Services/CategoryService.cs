using System.Collections.Generic;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using EshopRazor.Domain.Entities;
using EshopRazor.Application.Interfaces;
using EshopRazor.Infrastructure;

namespace EshopRazor.Application.Services
{
    public class CategoryService : ICategoryService
    {
        private readonly ApplicationDbContext _db;

        public CategoryService(ApplicationDbContext db)
        {
            _db = db;
        }

        public async Task AddAsync(Category c)
        {
            _db.Categories.Add(c);
            await _db.SaveChangesAsync();
        }

        public async Task DeleteAsync(int id)
        {
            var entity = await _db.Categories.FindAsync(id);
            if (entity != null)
            {
                _db.Categories.Remove(entity);
                await _db.SaveChangesAsync();
            }
        }

        public async Task<List<Category>> GetAllAsync()
        {
            return await _db.Categories
                .Include(c => c.Products).Where(c => c.IsActived == true)
                .ToListAsync();
        }

        public async Task<List<Category>> GetAllByInActivedAsync()
        {
            return await _db.Categories
                .Include(c => c.Products ).Where(catg => catg.IsActived == true)
                .ToListAsync();
        }


        public async Task<Category?> GetByIdAsync(int id)
        {
            return await _db.Categories
                .Include(c => c.Products)
                .FirstOrDefaultAsync(c => c.Id == id);
        }

        public async Task UpdateAsync(Category c)
        {
            _db.Categories.Update(c);
            await _db.SaveChangesAsync();
        }


        /// <summary>
        /// فعال و غیر فعال
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        public async Task ActivedAsync(int id)
        {
            var category = await _db.Categories.FindAsync(id);
            if (category != null)
            {
                //_db.Categories.Remove(entity);
                category.IsActived = !category.IsActived;
                await _db.SaveChangesAsync();
            }
        }
    }
}
