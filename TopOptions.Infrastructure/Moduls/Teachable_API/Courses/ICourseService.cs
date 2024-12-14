using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TopOptions.Models.DTOs.Helpers;
using TopOptions.Models.ViewModels.Courses;
using TopOptions.Models.ViewModels.SpecificCourse;

namespace TOOP.Infrastructure.Courses
{
    public interface ICourseService
    {
        Task<List<CourseVM>> GetAllCourses();
   
        Task<SpecificCourseVM> Get(int id);
        public Task<TopOptions.Models.ViewModels.SpecificCourse.SLectureVM> GetLecture(int CourseId, int LectureId);
        public Task<CourseVM> GetEnrollmentCourse(int CourseId);

    }
}
