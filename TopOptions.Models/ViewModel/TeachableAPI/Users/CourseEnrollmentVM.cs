using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TopOptions.Models.ViewModels.Users
{
   public class CourseEnrollmentVM
    {
        public int CourseId { get; set; }
        public string CourseName { get; set; }
        public DateTime EnrolledAt { get; set; }
        public bool IsActiveEnrollment { get; set; }
        public DateTime CompletedAt { get; set; }
        public int PercentComplete { get; set; }
    }
}
