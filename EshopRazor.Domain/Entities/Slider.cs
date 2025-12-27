using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EshopRazor.Domain.Entities
{
    public class Slider
    {
        public int Id { get; set; }
        public string Title { get; set; } = "";      // عنوان اسلاید
        public string Description { get; set; } = "";   // توضیحات اسلاید
        public string ImageUrl { get; set; } = "";   // مسیر تصویر
        public string Link { get; set; } = "";    // لینک (اختیاری)
        public bool IsActive { get; set; }      // فعال/غیرفعال
    }
}
