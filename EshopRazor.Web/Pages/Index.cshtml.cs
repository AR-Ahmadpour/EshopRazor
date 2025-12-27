using EshopRazor.Application.Interfaces;
using EshopRazor.Domain.Entities;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;

namespace EshopRazor.Web.Pages
{
    public class IndexModel : PageModel
    {
        private readonly IProductService _productService;
        private readonly IConfiguration Configuration;
        private readonly ISlider _slider;

        public List<Product> FestivalProducts { get; set; } = new();
        public List<Product> TopSellingProducts { get; set; } = new();
        public List<Slider> SliderItems { get; set; } = new();

        public IndexModel(IProductService productService, IConfiguration configuration,ISlider slider)
        {
            _productService = productService;
            Configuration = configuration;
            _slider = slider;
        }

        public async Task OnGet()
        {
            SliderItems = await _slider.GetAllSlidersAsync();

            FestivalProducts = await _productService.GetFestivalProductsAsync();
            TopSellingProducts = await _productService.GetTopSellingProductsAsync();

            @ViewData["Title"] = Configuration["SettingApp:CompanyName"];
            @ViewData["MessageFooter"] = Configuration["SettingApp:MsgFooter"];

        }
    }
}
