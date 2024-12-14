using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TopOptions.Models.ViewModels.SpecificCourse
{
    public class LectureSectionVM
    {
         
        public int id { get; set; }
        public string name { get; set; }
        public bool is_published { get; set; }
        public int position { get; set; }
        public List<LectureVM> lectures { get; set; }
    }
}
