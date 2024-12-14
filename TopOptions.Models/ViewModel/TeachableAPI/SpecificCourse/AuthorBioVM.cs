using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TopOptions.Models.ViewModels.SpecificCourse
{
    public class AuthorBioVM
    {
        public string profile_image_url { get; set; }
        public string bio { get; set; }
        public string name { get; set; }
        public int user_id { get; set; }
    }

}
