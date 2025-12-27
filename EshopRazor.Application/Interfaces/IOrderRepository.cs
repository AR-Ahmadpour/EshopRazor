using EshopRazor.Domain.Entities;
using System;


namespace EshopRazor.Application.Interfaces
{
    public interface IOrderRepository
    {
        Task<Order?> GetByIdAsync(int id, int userId);
        Task<List<Order>> GetUserOrdersAsync(int userId);
        Task AddAsync(Order order);
        Task UpdateAsync(Order order);
    }
}
