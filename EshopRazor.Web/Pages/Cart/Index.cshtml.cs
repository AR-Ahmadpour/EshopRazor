using EshopRazor.Application.DTOs;
using EshopRazor.Application.Interfaces;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace EshopRazor.Web.Pages.Cart;

public class IndexModel : PageModel
{
    private readonly ICartService _cart;
    public IndexModel(ICartService cart) { _cart = cart; }

    public List<CartItemDto> Items { get; set; } = new();
    public decimal Total { get; set; }

    public async Task OnGet()
    {
        Items = await _cart.GetAsync(HttpContext);
        Total = Items.Sum(i => i.LineTotal());
    }

    public async Task<IActionResult> OnPostRemove(int productId)
    {
        await _cart.RemoveAsync(HttpContext, productId);
        return RedirectToPage();
    }

    public async Task<IActionResult> OnPostUpdate(int productId, int qty)
    {
        await _cart.UpdateQuantityAsync(HttpContext, productId, qty);
        return RedirectToPage();
    }
}
