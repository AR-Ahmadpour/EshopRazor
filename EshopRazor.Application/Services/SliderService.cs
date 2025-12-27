using EshopRazor.Application.Interfaces;
using EshopRazor.Domain.Entities;
using EshopRazor.Infrastructure;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EshopRazor.Application.Services
{
    public class SliderService: ISlider
    {
        private readonly ApplicationDbContext _db;

        public SliderService(ApplicationDbContext db)
        {
            _db = db;
        }

        public async Task<List<Slider>> GetAllSlidersAsync()
        {
            return await _db.Sliders
            .Where(s => s.IsActive)
            .ToListAsync();
        }
    }
}
