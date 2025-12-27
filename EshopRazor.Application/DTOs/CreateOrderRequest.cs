using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EshopRazor.Application.DTOs
{
    public class CreateOrderRequest
    {
        public string RecipientName { get; set; } = "";
        public string AddressLine { get; set; } = "";
        public string City { get; set; } = "";
        public string PostalCode { get; set; } = "";
        public string Phone { get; set; } = "";
        public List<CreateOrderItemRequest> Items { get; set; } = new();
    }
}
