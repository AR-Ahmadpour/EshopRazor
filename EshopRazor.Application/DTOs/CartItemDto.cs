using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EshopRazor.Application.DTOs
{

    public class CartItemDto
    {
        public int ProductId { get; set; }
        public string Title { get; set; } = "";
        public decimal UnitPrice { get; set; }
        public int Quantity { get; set; }
        public string? ImageUrl { get; set; }

        public decimal LineTotal() => UnitPrice * Quantity;
    }
}
