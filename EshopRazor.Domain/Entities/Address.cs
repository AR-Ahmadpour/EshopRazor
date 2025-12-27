namespace EshopRazor.Domain.Entities
{
    public class Address
    {
        public int Id { get; set; }
        public int UserId { get; set; }
        public ApplicationUser? User { get; set; }
        public string Title { get; set; } = "";
        public string Street { get; set; } = "";
        public string City { get; set; } = "";
        public string Allay { get; set; } = "";
        public string PostalCode { get; set; } = "";
        public string Phone { get; set; } = "";
        public bool IsDefault { get; set; } = false;
    }
}
