using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Identity;
using EshopRazor.Domain.Entities;
using System.Threading.Tasks;

public class RegisterModel : PageModel
{
    private readonly UserManager<ApplicationUser> _userManager;
    private readonly SignInManager<ApplicationUser> _signInManager;
    private readonly IConfiguration Configuration;

    public RegisterModel(UserManager<ApplicationUser> userManager, SignInManager<ApplicationUser> signInManager, IConfiguration configuration)
    {
        _userManager = userManager;
        _signInManager = signInManager;
        Configuration = configuration;

    }

    [BindProperty]
    public InputModel Input { get; set; } = new();

    public class InputModel
    {
        [Required, EmailAddress]
        public string Email { get; set; } = "";
        [Required]
        public string FullName { get; set; } = "";
        [Required, DataType(DataType.Password)]
        public string Password { get; set; } = "";
        [Required, DataType(DataType.Password), Compare("Password")]
        public string ConfirmPassword { get; set; } = "";
    }

    public void OnGet() {
        @ViewData["Title"] = Configuration["SettingApp:CompanyName"];
        @ViewData["MessageFooter"] = Configuration["SettingApp:MsgFooter"];
        @ViewData["ConditionRegister"]= Configuration["SettingApp:Contract"];

    }

    public async Task<IActionResult> OnPostAsync()
    {
        if(!ModelState.IsValid) return Page();
        var user = new ApplicationUser { UserName = Input.Email, Email = Input.Email, FullName = Input.FullName };
        var result = await _userManager.CreateAsync(user, Input.Password);
        if(result.Succeeded)
        {
            await _signInManager.SignInAsync(user, isPersistent: false);
            return RedirectToPage("/Index");
        }
        foreach(var err in result.Errors) ModelState.AddModelError(string.Empty, err.Description);
        return Page();
    }
}
