using System.Threading.Tasks;
using EshopRazor.Domain.Entities;
using System.Collections.Generic;

namespace EshopRazor.Application.Interfaces
{
    public interface IOrderService
    {
        Task<Order> CreateOrderAsync(int userId, IEnumerable<OrderItem> items, string recipientName, string addressLine, string city, string postalCode, string phone);
        Task<List<Order>> GetOrdersForUserAsync(int userId);
        Task<Order?> GetByIdAsync(int id, int userId);
    }
}
