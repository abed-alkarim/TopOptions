using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using TopOptions.Data;
using TopOptions.Infrastructure.Moduls.Blog;
using TopOptions.Models.ViewModel.Blog;
using TopOptions.Models.ViewModel.ClientPortal;

namespace TopOptions.Web.Controllers
{
   
    public class BlogController : BaseController
    {
        private readonly IBlogService _blogService; 



        public BlogController(ApplicationDbContext context, IBlogService blogService) : base(context)
        {

            _blogService = blogService; 
        }
        public async Task<IActionResult> Index(int pageNumber = 1, int pageSize = 5)
        {

            BlogHomeVm model = new BlogHomeVm()
            {
                BlogList = _context.Blog.Where(d => d.IsActive == true && !d.IsDelete )  
                .OrderByDescending(x => x.CreatedAt)
                .Skip((pageNumber - 1) * pageSize)
                .Take(pageSize)
                .ToList(),
            };

            var totalBlogList = await _context.Blog.Where(d => d.IsActive == true).CountAsync();

            ViewBag.TotalAnalysisList = (int)Math.Ceiling(totalBlogList / (double)pageSize);

            ViewBag.PageNumber = pageNumber;
            ViewBag.PageSize = pageSize;


            return View(model);
        }

        public async Task<IActionResult> Details(int id)
        {
            var record = await _blogService.GetRecord(id);
            return View(record);
        }


    }
}
