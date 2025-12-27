using EshopRazor.Application.DTOs;
using EshopRazor.Application.Interfaces;
using EshopRazor.Infrastructure;
using Microsoft.AspNetCore.Http;
using System;
using System.Text;
using System.Text.Json;
using Microsoft.EntityFrameworkCore;



namespace EshopRazor.Application.Services
{

    public class CartService : ICartService
    {
        private const string SessionKey = "eshop_cart_v1";
        private readonly ApplicationDbContext _db;

        public CartService(ApplicationDbContext db) { _db = db; }

        private List<CartItemDto> Read(ISession session)
        {
            var data = session.GetString(SessionKey);
            if (string.IsNullOrEmpty(data)) return new List<CartItemDto>();
            return JsonSerializer.Deserialize<List<CartItemDto>>(data) ?? new List<CartItemDto>();
        }

        private void Write(ISession session, List<CartItemDto> list)
        {
            session.SetString(SessionKey, JsonSerializer.Serialize(list));
        }

        public async Task<List<CartItemDto>> GetAsync(HttpContext httpContext)
        {
            var session = httpContext.Session;
            var items = Read(session);
            // refresh prices/title from db to be safe
            if (items.Any())
            {
                var ids = items.Select(i => i.ProductId).ToList();
                var prods = await _db.Products.Where(p => ids.Contains(p.Id)).ToListAsync();
                foreach (var it in items)
                {
                    var p = prods.FirstOrDefault(x => x.Id == it.ProductId);
                    if (p != null)
                    {
                        it.UnitPrice = p.PriceAfterDiscount();
                        it.Title = p.Title;
                        //it.ImageUrl = p.ImageUrl; در تغییرات جدید تصاویر در لیستی از ProductImage
                    }
                }
            }
            return items;
        }

        public async Task AddAsync(HttpContext httpContext, int productId, int qty = 1)
        {
            var session = httpContext.Session;
            var items = Read(session);
            var existing = items.FirstOrDefault(x => x.ProductId == productId);
            if (existing != null)
            {
                existing.Quantity += qty;
            }
            else
            {
                var p = await _db.Products.FindAsync(productId);
                if (p == null) throw new Exception("Product not found");
                items.Add(new CartItemDto
                {
                    ProductId = p.Id,
                    Title = p.Title,
                    UnitPrice = p.PriceAfterDiscount(),
                    Quantity = qty,
                    //ImageUrl = p.ImageUrl   در تغییرات جدید تصاویر در لیستی از ProductImage
                });
            }
            Write(session, items);
        }

        public async Task UpdateQuantityAsync(HttpContext httpContext, int productId, int qty)
        {
            var session = httpContext.Session;
            var items = Read(session);
            var item = items.FirstOrDefault(x => x.ProductId == productId);
            if (item != null)
            {
                if (qty <= 0) items.Remove(item);
                else item.Quantity = qty;
                Write(session, items);
            }
        }

        public Task RemoveAsync(HttpContext httpContext, int productId)
        {
            var session = httpContext.Session;
            var items = Read(session);
            items.RemoveAll(x => x.ProductId == productId);
            Write(session, items);
            return Task.CompletedTask;
        }

        public Task ClearAsync(HttpContext httpContext)
        {
            var session = httpContext.Session;
            session.Remove(SessionKey);
            return Task.CompletedTask;
        }

        public async Task<decimal> GetTotalAsync(HttpContext httpContext)
        {
            var items = await GetAsync(httpContext);
            return items.Sum(i => i.LineTotal());
        }
    }
}
