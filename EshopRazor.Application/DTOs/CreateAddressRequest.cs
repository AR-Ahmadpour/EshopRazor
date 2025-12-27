

namespace EshopRazor.Application.DTOs
{
    public class CreateAddressRequest
    {
        public string Title { get; set; } = "";
        public string Street { get; set; } = "";
        public string City { get; set; } = "";
        public string PostalCode { get; set; } = "";
        public string Phone { get; set; } = "";
        public bool IsDefault { get; set; }
    }

}
