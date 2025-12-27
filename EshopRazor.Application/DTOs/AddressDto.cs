namespace EshopRazor.Application.DTOs
{
    public class AddressDto
    {
        public int Id { get; set; }
        public string Title { get; set; } = "";
        public string Street { get; set; } = "";
        public string City { get; set; } = "";
        public string PostalCode { get; set; } = "";
        public string Phone { get; set; } = "";
        public bool IsDefault { get; set; }
    }
}