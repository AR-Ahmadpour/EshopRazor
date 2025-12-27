using Microsoft.AspNetCore.Http;
using System.ComponentModel.DataAnnotations;
using EshopRazor.Domain.Entities;

public class ProductVM
{
    public int Id { get; set; }

    [Required, MaxLength(200)]
    public string Title { get; set; } = "";

    public string Description { get; set; } = "";

    [Required]
    public decimal Price { get; set; }

    public DiscountType DiscountType { get; set; } = DiscountType.None;

    public decimal DiscountValue { get; set; } = 0m;

    public bool IsFestival { get; set; }
    public bool IsActive { get; set; }
    public IFormFile? ImageFile { get; set; }
    public string? ImageUrl { get; set; }

    [Required]
    public int CategoryId { get; set; }

    public bool IsPublished { get; set; } = true;
}
