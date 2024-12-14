using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks; 

namespace TopOptions.Models.ViewModels.SpecificCourse
{
    public class SLectureVM
    {
        public int id { get; set; }
        public string name { get; set; }
        public int position { get; set; }
        public bool is_published { get; set; }
        public int lecture_section_id { get; set; }
        public List<SAttachment> attachments
        {
            get; set;
        }
    }
}
