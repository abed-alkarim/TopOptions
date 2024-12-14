using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks; 

namespace TopOptions.Models.ViewModels.SpecificCourse
{

    public class SpecificCourseVM
    {
        public Course course { get; set; }
        
        public int id { get; set; }
        public string name { get; set; }
        public string heading { get; set; }
        public string description { get; set; }
        public bool is_published { get; set; }
        public string image_url { get; set; }
        public List<LectureSectionVM> lecture_sections { get; set; }
        public AuthorBioVM author_bio { get; set; }
    }

    public class Course
    {
        public List<LectureSectionVM> lecture_sections { get; set; }
        public AuthorBioVM author_bio { get; set; }
        public int id { get; set; }
        public string name { get; set; }
        public string heading { get; set; }
        public string description { get; set; }
        public bool is_published { get; set; }
        public string image_url { get; set; }
    }





}
