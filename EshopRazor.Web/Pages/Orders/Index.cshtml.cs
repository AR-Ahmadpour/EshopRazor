using EshopRazor.Application.Services;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace EshopRazor.Web.Pages.Orders;

public class IndexModel : PageModel
{
    private readonly OrderService _order;
    public IndexModel(OrderService order) { _order = order; }
    public List<EshopRazor.Application.DTOs.OrderDto> Orders { get; set; } = new();

    public async Task OnGet()
    {
        var userId = int.Parse(User.FindFirst("sub")?.Value ?? "0");
        Orders = await _order.GetUserOrdersAsync(userId);
    }
}
