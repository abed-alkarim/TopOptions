using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TopOptions.Models.ViewModels.Users
{
   public class UserVM
    {
        public int Id { get; set; }
        public string Email { get; set; }
        public string Name { get; set; }
        public string Src { get; set; }
        public string Role { get; set; }
        public string LastSignInIp { get; set; }
        public List<CourseEnrollmentVM> Courses { get; set; }
    }
}
