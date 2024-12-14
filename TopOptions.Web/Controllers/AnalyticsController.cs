using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using TopOptions.Data;
using TopOptions.Infrastructure.Moduls.Analytics;
using TopOptions.Models.ViewModel.ClientPortal;

namespace TopOptions.Web.Controllers
{
    [Authorize] 
    public class AnalyticsController : BaseController
    {
        private readonly IAnalyticsService _analyticsService; 



        public AnalyticsController(ApplicationDbContext context, IAnalyticsService IAnalyticsService) : base(context)
        {

            _analyticsService = IAnalyticsService; 
        }
        public async Task<IActionResult> Index(int pageNumber = 1, int pageSize = 5)
        {

            AnalyticsHomePageVm model = new AnalyticsHomePageVm()
            {
                AnalysisList = _context.AnalyticsProduct.Where(d => d.IsActive == true && !d.IsDelete )  
                .OrderByDescending(x => x.CreatedAt)
                .Skip((pageNumber - 1) * pageSize)
                .Take(pageSize)
                .ToList(),
            };

            var totalAnalysisList = await _context.AnalyticsProduct.Where(d => d.IsActive == true && !d.IsDelete).CountAsync();

            ViewBag.TotalAnalysisList = (int)Math.Ceiling(totalAnalysisList / (double)pageSize);

            ViewBag.PageNumber = pageNumber;
            ViewBag.PageSize = pageSize;


            return View(model);
        }

        public async Task<IActionResult> Details(int? id)
        {

            AnalyticsHomePageVm model = new AnalyticsHomePageVm()
            {
                Analysis = _context.AnalyticsProduct.Where(d => d.IsActive == true && !d.IsDelete && d.Id ==id)
                .FirstOrDefault(),
            }; 
            return View(model);
        }
        public async Task<IActionResult> GetAll(int page = 1, int pageSize = 5)
        {
            var analysisList = await _context.AnalyticsProduct
                .Where(d => d.IsActive == true && !d.IsDelete)
                .OrderByDescending(x => x.CreatedAt)
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync();

            // create a new object to store the necessary data
            var jsonData = new
            {
                analysisList = analysisList,
                currentPage = page,
                totalPages = (int)Math.Ceiling(await _context.AnalyticsProduct
                    .Where(d => d.IsActive == true && !d.IsDelete)
                    .CountAsync() / (double)pageSize)
            };

            // return the JSON data
            return Json(jsonData);
        }


    }
}

//public async Task<JsonResult> GetAll(int pageNumber = 1, int pageSize = 5)
//{
//    AnalyticsHomePageVm model = new AnalyticsHomePageVm()
//    {
//        AnalysisList = await _context.AnalyticsProduct
//            .Where(d => d.IsActive == true)
//            .OrderByDescending(x => x.CreatedAt)
//            .Skip((pageNumber - 1) * pageSize)
//            .Take(pageSize)
//            .ToListAsync()
//    };

//    var totalAnalysisList = await _context.SingleRecommendation
//        .Where(d => d.IsActive == true)
//        .CountAsync();

//    ViewBag.TotalAnalysisList = (int)Math.Ceiling(totalAnalysisList / (double)pageSize);
//    ViewBag.PageNumber = pageNumber;
//    ViewBag.PageSize = pageSize;

//    return Json(model);
//}



//public async Task<IActionResult> Index(int page = 1, int pageSize = 5)
//{
//    int skip = (page - 1) * pageSize;

//    AnalyticsHomePageVm model = new AnalyticsHomePageVm()
//    {
//        AnalysisList = _context.AnalyticsProduct
//            .Where(d => d.IsActive == true)
//            .OrderByDescending(s => s.CreatedAt)
//            .Skip(skip)
//            .Take(pageSize)
//            .ToList()
//    };
//    ViewBag.PageSize = pageSize;
//    ViewBag.page = page;
//    return View(model);
//}