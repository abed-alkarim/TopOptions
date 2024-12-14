using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks; 

namespace TopOptions.Models.ViewModels.Courses
{
    public class CourseVM
    { 
        public int Id { get; set; }

        [Display(Name="إسم الكورس ")]
        public string Name { get; set; }

        [Display(Name = " العنوان ")] 
        public string Heading { get; set; }

        [Display(Name = "تفاصيل الكورس  ")] 
        public string Description { get; set; }

        [Display(Name = "حالة الكورس    ")] 
        public bool Is_Published { get; set; }

        [Display(Name = "صورة الكورس     ")] 
        public string image_url { get; set; }

        [Display(Name = "اقسام المحاضرات  ")] 
        public List<string> LectureSections { get; set; }
        public string AuthorBio { get; set; }
    }
}
