using System.Collections.Generic;
using System.Threading.Tasks;
using EshopRazor.Domain.Entities;

namespace EshopRazor.Application.Interfaces
{
    public interface ICategoryService
    {
        Task<List<Category>> GetAllAsync();
        Task<List<Category>> GetAllByInActivedAsync();

        Task<Category?> GetByIdAsync(int id);
        Task AddAsync(Category c);
        Task UpdateAsync(Category c);
        Task ActivedAsync(int id);
        Task DeleteAsync(int id);

    }
}
