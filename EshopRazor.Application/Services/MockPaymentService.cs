using EshopRazor.Application.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EshopRazor.Application.Services
{

    public class MockPaymentService : IPaymentService
    {
        public Task<(bool success, string transactionId)> ChargeAsync(decimal amount, string currency = "USD")
        {
            // شبیه‌سازی: همیشه موفق (در dev)
            var tx = Guid.NewGuid().ToString("N");
            return Task.FromResult((true, tx));
        }
    }
}
