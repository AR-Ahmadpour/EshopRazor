using EshopRazor.Application.DTOs;
using Microsoft.AspNetCore.Http;
using System;

namespace EshopRazor.Application.Interfaces
{

    public interface ICartService
    {
        Task<List<CartItemDto>> GetAsync(HttpContext httpContext);
        Task AddAsync(HttpContext httpContext, int productId, int qty = 1);
        Task UpdateQuantityAsync(HttpContext httpContext, int productId, int qty);
        Task RemoveAsync(HttpContext httpContext, int productId);
        Task ClearAsync(HttpContext httpContext);
        Task<decimal> GetTotalAsync(HttpContext httpContext);
    }
}
