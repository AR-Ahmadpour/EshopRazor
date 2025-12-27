namespace EshopRazor.Domain.Entities
{
    public enum DiscountType { None = 0, Amount = 1, Percent = 2 }

    public class Product
    {
        public int Id { get; set; }
        public string Title { get; set; } = "";
        public string Description { get; set; } = "";
        public decimal Price { get; set; }
        public DiscountType DiscountType { get; set; } = DiscountType.None;
        public decimal DiscountValue { get; set; } = 0m;
        public bool IsFestival { get; set; } = false;
        public bool IsActive { get; set; } = true;
        public int CategoryId { get; set; }
        public Category? Category { get; set; }
        public List<Review> Reviews { get; set; } = new();
        public bool IsPublished { get; set; } = true;
        //public string? ImageUrl { get; set; }           // e.g. "/uploads/products/{id}/{file}"
        public List<ProductImage> ProductImages { get; set; } = new();
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        public decimal PriceAfterDiscount()
        {
            if (DiscountType == DiscountType.Amount) return Math.Max(0, Price - DiscountValue);
            if (DiscountType == DiscountType.Percent) return Math.Max(0, Price * (1 - DiscountValue / 100m));
            return Price;
        }
    }
}
