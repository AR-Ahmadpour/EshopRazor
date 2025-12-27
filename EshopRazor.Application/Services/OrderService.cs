using EshopRazor.Application.DTOs;
using EshopRazor.Application.Interfaces;
using EshopRazor.Domain.Entities;
using EshopRazor.Infrastructure;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace EshopRazor.Application.Services
{
    public class OrderService 
    {
        //private readonly ApplicationDbContext _db;
        //public OrderService(ApplicationDbContext db) { _db = db; }
        private readonly IOrderRepository _repository;
        public OrderService(IOrderRepository repository)
        {
            _repository = repository;
        }


        public async Task<List<OrderDto>> GetUserOrdersAsync(int userId)
        {
            var orders = await _repository.GetUserOrdersAsync(userId);

            return orders.Select(o => new OrderDto
            {
                Id = o.Id,
                CreatedAt = o.CreatedAt,
                Total = o.Total,
                Status = o.Status,
                Items = o.Items.Select(i => new OrderItemDto
                {
                    ProductId = i.ProductId,
                    Quantity = i.Quantity,
                    UnitPrice = i.UnitPrice,
                    ProductName = i.Product?.Title ?? ""
                }).ToList()
            }).ToList();
        }


        public async Task<int> CreateOrderAsync(int userId, CreateOrderRequest req)
        {
            var order = new Order
            {
                UserId = userId,
                RecipientName = req.RecipientName,
                AddressLine = req.AddressLine,
                City = req.City,
                PostalCode = req.PostalCode,
                Phone = req.Phone
            };

            foreach (var item in req.Items)
            {
                order.Items.Add(new OrderItem
                {
                    ProductId = item.ProductId,
                    Quantity = item.Quantity,
                    UnitPrice = await GetProductPrice(item.ProductId)
                });
            }

            order.Total = order.Items.Sum(x => x.UnitPrice * x.Quantity);

            await _repository.AddAsync(order);
            return order.Id;
        }

        // به سادگی، ولی در پروژه واقعی باید از ProductService استفاده شود
        private Task<decimal> GetProductPrice(int productId)
        {
            return Task.FromResult(100m); // مقدار تستی
        }

        public async Task<bool> UpdateStatusAsync(int orderId, int userId, string status)
        {
            var order = await _repository.GetByIdAsync(orderId, userId);
            if (order == null) return false;

            order.Status = status;
            await _repository.UpdateAsync(order);
            return true;
        }
    }
}
