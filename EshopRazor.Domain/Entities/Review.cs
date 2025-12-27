namespace EshopRazor.Domain.Entities
{
    public class Review
    {
        public int Id { get; set; }
        public int ProductId { get; set; }
        public Product? Product { get; set; }
        public string AuthorName { get; set; } = "Anonymous";
        public string Content { get; set; } = "";
        public int Rating { get; set; } = 5;
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    }
}
