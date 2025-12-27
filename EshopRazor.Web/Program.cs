using EshopRazor.Application.Interfaces;
using EshopRazor.Application.Repositories;
using EshopRazor.Application.Services;
using EshopRazor.Domain.Entities;
using EshopRazor.Infrastructure;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddDbContext<ApplicationDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("ShopConnection")));


//فراخوانی تنظیمات ارسال ایمیل 
//builder.Services.Configure<SmtpOptions>(builder.Configuration.GetSection("Smtp"));


// Identity
builder.Services.AddIdentity<ApplicationUser, IdentityRole<int>>(options => {
    options.Password.RequireDigit = true;
    options.Password.RequiredLength = 8;
    options.Password.RequireNonAlphanumeric = false;
    options.Password.RequireUppercase = true;
    options.Lockout.MaxFailedAccessAttempts = 5;
})
.AddEntityFrameworkStores<ApplicationDbContext>()
.AddDefaultTokenProviders();



builder.Services.AddRazorPages().AddRazorRuntimeCompilation();
//builder.Services.AddSession(options => {
//    options.IdleTimeout = TimeSpan.FromHours(9);
//    options.Cookie.HttpOnly = true;
//    options.Cookie.SameSite = Microsoft.AspNetCore.Http.SameSiteMode.Strict;
//    options.Cookie.SecurePolicy = Microsoft.AspNetCore.Http.CookieSecurePolicy.Always;
//});


builder.Services.AddSession(options =>
{
    options.IdleTimeout = TimeSpan.FromHours(4);
    options.Cookie.HttpOnly = true;
    options.Cookie.IsEssential = true;

    if (builder.Environment.IsDevelopment())
    {
        options.Cookie.SameSite = SameSiteMode.Lax;
        options.Cookie.SecurePolicy = CookieSecurePolicy.SameAsRequest;
    }
});






// security headers (basic)
builder.Services.AddAntiforgery();

// application services
builder.Services.AddScoped<IProductService, ProductService>();
//builder.Services.AddScoped<IOrderService, OrderService>();
builder.Services.AddScoped<ICategoryService, CategoryService>();
builder.Services.AddScoped<ICartService, CartService>();
builder.Services.AddScoped<IPaymentService, MockPaymentService>();
builder.Services.AddScoped<IEmailSender, SmtpEmailSenderService>();
builder.Services.AddScoped<ISlider, SliderService>();
builder.Services.AddScoped<IAddressRepository, AddressRepository>();






// Repository ها
builder.Services.AddScoped<IAddressRepository, AddressRepository>();
builder.Services.AddScoped<IOrderRepository, OrderRepository>();

// Service لایه
builder.Services.AddScoped<AddressService>();
builder.Services.AddScoped<OrderService>();


// Session 
builder.Services.AddDistributedMemoryCache();
builder.Services.AddSession(options => {
    options.IdleTimeout = TimeSpan.FromHours(4);
    options.Cookie.HttpOnly = true;
    options.Cookie.IsEssential = true;
});




var app = builder.Build();
app.Use(async (context, next) =>
{
    context.Response.Headers["X-Content-Type-Options"] = "nosniff";
    context.Response.Headers["X-Frame-Options"] = "DENY";
    context.Response.Headers["Referrer-Policy"] = "no-referrer";
    // CSP simplified - adjust to your external CDNs as needed
    context.Response.Headers["Content-Security-Policy"] = "default-src 'self'; script-src 'self' https://cdn.jsdelivr.net; style-src 'self' 'unsafe-inline' https://cdn.jsdelivr.net; img-src 'self' data:;";
    await next();
});


if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();
app.UseRouting();
app.UseAuthentication();
app.UseAuthorization();
app.UseSession();
app.MapRazorPages();

// Ensure uploads folder exists
var uploadsRoot = Path.Combine(app.Environment.WebRootPath ?? "wwwroot", "uploads", "products");
Directory.CreateDirectory(uploadsRoot);

// Seed roles and admin user
using (var scope = app.Services.CreateScope())
{
    var roleMgr = scope.ServiceProvider.GetRequiredService<RoleManager<IdentityRole<int>>>();
    var userMgr = scope.ServiceProvider.GetRequiredService<UserManager<ApplicationUser>>();
    var cfg = scope.ServiceProvider.GetRequiredService<IConfiguration>();
    var adminEmail = cfg["Admin:Email"] ?? "ahmadpour@eshop.local";
    var adminPass = cfg["Admin:Password"] ?? "Admin!";

    string[] roles = new[] { "Admin", "User" };
    foreach (var r in roles) if (!await roleMgr.RoleExistsAsync(r)) await roleMgr.CreateAsync(new IdentityRole<int>(r));

    var admin = await userMgr.FindByEmailAsync(adminEmail);
    if (admin == null)
    {
        admin = new ApplicationUser { UserName = adminEmail, Email = adminEmail, EmailConfirmed = true, FullName = "مدیر", IsAdmin = true };
        var res = await userMgr.CreateAsync(admin, adminPass);
        if (res.Succeeded) await userMgr.AddToRoleAsync(admin, "Admin");
    }
}

app.Run();
