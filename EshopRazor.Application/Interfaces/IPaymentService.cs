using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EshopRazor.Application.Interfaces
{
    public interface IPaymentService
    {
        /// <summary>پرداخت شبیه‌سازی شده — در پروژه واقعی این را با درگاه پولی جایگزین کنید.</summary>
        Task<(bool success, string transactionId)> ChargeAsync(decimal amount, string currency = "IRI");
    }
}
