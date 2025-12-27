using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using EshopRazor.Application.Interfaces;
using EshopRazor.Domain.Entities;
using System.Text.Json;
using System.Linq;
using System.Collections.Generic;
using System.Threading.Tasks;
using EshopRazor.Infrastructure;

public class DetailsModel : PageModel
{
    private readonly IProductService _ps;
    private readonly ApplicationDbContext _db;
    public DetailsModel(IProductService ps, ApplicationDbContext db) { _ps = ps; _db = db; }
    public Product Product { get; set; } = new();

    public async Task OnGetAsync(int id)
    {
        var p = await _ps.GetByIdAsync(id);
        if (p==null) { RedirectToPage("/Index"); return; }
        Product = p;
    }

    public async Task<IActionResult> OnPostAddToCartAsync(int productId, int qty = 1)
    {
        var cartJson = HttpContext.Session.GetString("Cart") ?? "[]";
        var cart = JsonSerializer.Deserialize<List<CartItem>>(cartJson) ?? new List<CartItem>();
        var item = cart.FirstOrDefault(i=>i.ProductId==productId);
        if (item==null) cart.Add(new CartItem(){ ProductId=productId, Quantity=qty });
        else item.Quantity += qty;
        HttpContext.Session.SetString("Cart", JsonSerializer.Serialize(cart));
        return RedirectToPage("/Cart/Index");
    }

    public class CartItem { public int ProductId { get; set; } public int Quantity { get; set; } }
}
