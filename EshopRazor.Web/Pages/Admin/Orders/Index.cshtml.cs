using Microsoft.AspNetCore.Mvc.RazorPages;
using EshopRazor.Infrastructure;
using Microsoft.EntityFrameworkCore;

namespace EshopRazor.Web.Admin.Pages.Orders;

public class IndexModel : PageModel
{
    private readonly ApplicationDbContext _db;
    public IndexModel(ApplicationDbContext db) { _db = db; }
    public List<EshopRazor.Domain.Entities.Order> Orders { get; set; } = new();

    public async Task OnGet()
    {
        Orders = await _db.Orders.Include(o => o.User).OrderByDescending(o => o.CreatedAt).ToListAsync();
    }
}
