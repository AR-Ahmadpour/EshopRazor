namespace EshopRazor.Domain.Entities
{
    public class Category
    {
        public int Id { get; set; }
        public string Name { get; set; } = "";
        public bool IsActived { get; set; } = true;
        public string Description { get; set; } = "";
        public List<Product> Products { get; set; } = new();
    }
}
