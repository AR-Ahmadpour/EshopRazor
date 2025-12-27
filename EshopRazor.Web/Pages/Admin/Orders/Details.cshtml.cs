using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using EshopRazor.Infrastructure;
using Microsoft.EntityFrameworkCore;

namespace EshopRazor.Web.Admin.Pages.Orders;

public class DetailsModel : PageModel
{
    private readonly ApplicationDbContext _db;
    public DetailsModel(ApplicationDbContext db) { _db = db; }

    public EshopRazor.Domain.Entities.Order? Order { get; set; }

    [BindProperty] public string NewStatus { get; set; } = "";

    public async Task<IActionResult> OnGet(int id)
    {
        Order = await _db.Orders.Include(o => o.Items).ThenInclude(i => i.Product).Include(o => o.User).FirstOrDefaultAsync(o => o.Id == id);
        if (Order == null) return NotFound();
        return Page();
    }

    public async Task<IActionResult> OnPostChangeStatus(int id)
    {
        var order = await _db.Orders.FindAsync(id);
        if (order == null) return NotFound();
        order.Status = NewStatus;
        await _db.SaveChangesAsync();
        return RedirectToPage(new { id });
    }
}
