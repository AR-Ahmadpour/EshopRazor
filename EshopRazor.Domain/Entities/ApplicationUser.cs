using Microsoft.AspNetCore.Identity;

namespace EshopRazor.Domain.Entities
{
    public class ApplicationUser : IdentityUser<int>
    {
        public string FullName { get; set; } = "";
        public bool IsAdmin { get; set; } = false;
        public List<Address> Addresses { get; set; } = new();
        public List<Order> Orders { get; set; } = new();

    }

}
