using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Identity;
using EshopRazor.Domain.Entities;
using System.Threading.Tasks;

public class LoginModel : PageModel
{
    private readonly SignInManager<ApplicationUser> _signInManager;
    private readonly IConfiguration Configuration;

    public LoginModel(SignInManager<ApplicationUser> signInManager, IConfiguration configuration    )
    {
        _signInManager = signInManager;
        Configuration = configuration;
    }


    [BindProperty]
    public InputModel Input { get; set; } = new();

    public class InputModel
    {
        [Required, EmailAddress] public string Email { get; set; } = "";
        [Required, DataType(DataType.Password)] public string Password { get; set; } = "";
        public bool RememberMe { get; set; }
    }

    public void OnGet() {
        ViewData["Title"] = Configuration["SettingApp:CompanyName"];
        ViewData["MessageFooter"] = Configuration["SettingApp:MsgFooter"];
    }

    public async Task<IActionResult> OnPost()
    {

        if (!ModelState.IsValid) return Page();
        var result = await _signInManager.PasswordSignInAsync(Input.Email, Input.Password, Input.RememberMe, lockoutOnFailure: true);
        if(result.Succeeded) return RedirectToPage("/Index");
        if(result.IsLockedOut) ModelState.AddModelError(string.Empty, "حساب قفل شده است.");
        else ModelState.AddModelError(string.Empty, "ورود ناموفق.");
        return Page();
    }
}
