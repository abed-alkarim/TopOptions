using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TopOptions.Models.DTOs.Plan
{
   public  class CreateCoursePlanDto 
    {
        [Required(ErrorMessage = "اسم الخطة مطلوب")]
        public string Name { get; set; }
        [Required(ErrorMessage = "سعر الخطة مطلوب")]
        public float Price { get; set; }
        [Required(ErrorMessage = "المدة مطلوبة")]
        public int Duration { get; set; }
        [Required(ErrorMessage = "الوصف مطلوب")]
        public string Description { get; set; }
        

    }
}
