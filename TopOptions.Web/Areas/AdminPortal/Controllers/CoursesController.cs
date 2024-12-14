 
 using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using Newtonsoft.Json;
using RestSharp;
using TopOptions.Data;
using TOOP.Infrastructure.Courses;
using TopOptions.Models.Const;
using  TopOptions.Web.Areas.AdminPortal.Filters;

namespace TopOptions.Web.Areas.AdminPortal.Controllers
{
    [Area("AdminPortal")]
    public class CoursesController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly ICourseService _CoursesService;

        public CoursesController(ApplicationDbContext context, ICourseService ICourseService)
        {
            _context = context;
            _CoursesService = ICourseService;
        }

        //[NewAuthorise(AppPermission.Courses)] 
        public async Task<IActionResult> Index()
        {
            return View(await _CoursesService.GetAllCourses());
        }

        [NewAuthorise(AppPermission.Courses)]
        public async Task<IActionResult> Details(int id)
        {

            return View(await _CoursesService.Get(id));
        }

        [NewAuthorise(AppPermission.Courses)]
        [Route("LectureDetails/{courseId}/{LectureId}")]
        public async Task<IActionResult> LectureDetails(int courseId, int LectureId)
        {
            return View(await _CoursesService.GetLecture(courseId, LectureId));
        }




    }
}
