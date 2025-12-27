using EshopRazor.Application.DTOs;
using EshopRazor.Application.Interfaces;
using EshopRazor.Application.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace EshopRazor.Web.Pages.Checkout;

public class IndexModel : PageModel
{
    private readonly ICartService _cart;
    private readonly OrderService _orderService;
    private readonly IPaymentService _payment;
    private readonly IEmailSender _email;

    public IndexModel(ICartService cart, OrderService orderService, IPaymentService payment, IEmailSender email)
    {
        _cart = cart; _orderService = orderService; _payment = payment; _email = email;
    }

    public List<CartItemDto> Items { get; set; } = new();
    [BindProperty] public CreateOrderRequest OrderRequest { get; set; } = new();

    public async Task<IActionResult> OnGet()
    {
        Items = await _cart.GetAsync(HttpContext);
        if (!Items.Any()) return RedirectToPage("/Cart/Index");
        return Page();
    }

    public async Task<IActionResult> OnPostPay()
    {
        Items = await _cart.GetAsync(HttpContext);
        if (!Items.Any()) { ModelState.AddModelError("", "سبد شما خالیست"); return Page(); }

        // map cart items to order request items
        OrderRequest.Items = Items.Select(i => new CreateOrderItemRequest { ProductId = i.ProductId, Quantity = i.Quantity }).ToList();
        var total = Items.Sum(i => i.LineTotal());

        // پرداخت (شبیه‌ساز)
        var (success, tx) = await _payment.ChargeAsync(total, "USD");
        if (!success) { ModelState.AddModelError("", "پرداخت ناموفق"); return Page(); }

        // ثبت سفارش
        var userId = int.Parse(User.FindFirst("sub")?.Value ?? "0"); // or use UserManager
        var orderId = await _orderService.CreateOrderAsync(userId, OrderRequest);

        // ارسال ایمیل تأیید
        var userEmail = User.Identity?.Name ?? ""; // یا از claim ایمیل بگیر
        await _email.SendEmailAsync(userEmail, "سفارش شما ثبت شد", $"سفارش #{orderId} با تراکنش {tx} ثبت شد.");

        // پاکسازی سبد
        await _cart.ClearAsync(HttpContext);

        return RedirectToPage("/Orders/Success", new { id = orderId });
    }
}
