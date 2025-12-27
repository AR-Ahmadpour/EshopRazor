using EshopRazor.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EshopRazor.Application.Interfaces
{
    public interface ISlider
    {
        Task<List<Slider>> GetAllSlidersAsync();
    }
}
