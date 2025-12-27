using System.Collections.Generic;
using System.Threading.Tasks;
using EshopRazor.Domain.Entities;

namespace EshopRazor.Application.Interfaces
{
    public interface IProductService
    {
        Task<List<Product>> GetAllAsync();
        Task<Product?> GetByIdAsync(int id);
        Task AddAsync(Product p);
        Task UpdateAsync(Product p);
        Task DeleteAsync(int id);
 
        /// <summary>
        /// دریافت محصولات جشنواره
        /// </summary>
        /// <param name="take">تعداد محصولی که باید برگردانده شود (پیش‌فرض 5)</param>
        Task<List<Product>> GetFestivalProductsAsync(int take = 5);

        /// <summary>
        /// دریافت محصولات پرفروش
        /// </summary>
        /// <param name="take">تعداد محصولی که باید برگردانده شود (پیش‌فرض 6)</param>
        Task<List<Product>> GetTopSellingProductsAsync(int take = 6);

        Task AddImageAsync(int productId, string imageUrl);

        Task DeleteImageAsync(int imageId);
    }
}
