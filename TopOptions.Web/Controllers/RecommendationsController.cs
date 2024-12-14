using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using TopOptions.Data;
using TopOptions.Infrastructure.Moduls.Recommendations;
using TopOptions.Models.Entities.SingleRecommendations;
using TopOptions.Models.ViewModel.ClientPortal;
using TopOptions.Models.ViewModel.Recommendation;

namespace TopOptions.Web.Controllers
{
    [Authorize] 
    public class RecommendationsController : BaseController
    {
        //private readonly IMultiRecommendations _MultiRecommendations;
        private readonly ISingleRecommendations _SingleRecommendations;
        private readonly IStrategicRecommendationService _strategicRecommendationService;

 
       
        public RecommendationsController(ApplicationDbContext context, IStrategicRecommendationService IStrategicRecommendationService, ISingleRecommendations ISingleRecommendations) : base(context)
        {


            _SingleRecommendations = ISingleRecommendations;
            _strategicRecommendationService = IStrategicRecommendationService;
        }


        public async Task<IActionResult> Index(int pageNumber = 1, int pageSize = 5)
        {
            ProductHomePageVm model = new ProductHomePageVm()
            {
                SingleRecommendationList = _context.SingleRecommendation
         .Where(d => d.IsActive == true && !d.IsDelete)
          .Include(d => d.Symbol)
          .Include(d => d.SingleType)
          
          .OrderByDescending(x => x.CreatedAt)
          .Skip((pageNumber - 1) * pageSize)
          .Take(pageSize)
          .ToList(),


                ClosedSingleRecommendationList = _context.SingleRecommendation
          .Where(d => d.IsActive == true && d.ProductStatus == TopOptions.Models.Enums.ProductStatus.closed && !d.IsDelete)
          .Include(d => d.Symbol)
          .Include(d => d.SingleType)

          .OrderByDescending(x => x.CreatedAt)
          .Skip((pageNumber - 1) * pageSize)
          .Take(pageSize)
          .ToList(),




                StockList = (List<TopOptions.Models.Entities.Stock.Stock>)_context.Stock
       .Where(d => d.IsActive == true && !d.IsDelete)
          .Include(d => d.Symbol)
          .OrderByDescending(x => x.CreatedAt)
          .Skip((pageNumber - 1) * pageSize)
          .Take(pageSize)
          .ToList(),
                StrategicRecList = _context.SCRecommendations
          .Include(d => d.Symbol)
          .Where(d => d.IsActive == true && !d.IsDelete)
          .Include(d => d.Type).Include(d => d.Side)
          .OrderByDescending(x => x.CreatedAt)
          .Skip((pageNumber - 1) * pageSize)
          .Take(pageSize)
          .ToList(),


            };


            var totalSingleRecommendations = await _context.SingleRecommendation.Where(d => d.IsActive == true).CountAsync();
            var totalStocks = await _context.Stock.Where(d => d.IsActive == true).CountAsync();
            var totalStrategicRecs = await _context.SCRecommendations.Where(d => d.IsActive == true).CountAsync();

            ViewBag.TotalSingleRecommendations = (int)Math.Ceiling(totalSingleRecommendations / (double)pageSize);
            ViewBag.TotalStocks = (int)Math.Ceiling(totalStocks / (double)pageSize);
            ViewBag.TotalStrategicRecs = (int)Math.Ceiling(totalStrategicRecs / (double)pageSize);

            ViewBag.PageNumber = pageNumber;
            ViewBag.PageSize = pageSize;

            return View(model);
        }
         
        public async Task<IActionResult> GetSingles()
        {
            var SingleList = await _context.SingleRecommendation.Include(d=>d.SingleType).Include(d => d.Symbol)
                .Where(d => d.IsActive == true && !d.IsDelete)
                .OrderByDescending(x => x.ClosedAt)
                .OrderByDescending(x => x.CreatedAt)
                .ToListAsync();

              
             var jsonData = new
            {
                SingleList = SingleList ,
            };

            // return the JSON data
            return Json(jsonData);
        }
        public async Task<IActionResult> GetMulties()
        { 

            var MultiList = await _context.SCRecommendations.Include(d => d.Type).Include(d => d.Symbol).Include(d => d.Side)
               .Where(d => d.IsActive == true && !d.IsDelete)
                  .OrderByDescending(x => x.ClosedAt)
                .OrderByDescending(x => x.CreatedAt) 
               .ToListAsync(); 
            // create a new object to store the necessary data
            var jsonData = new
            {
                MultiList = MultiList,
    
            };

            // return the JSON data
            return Json(jsonData);
        }
        public async Task<IActionResult> GetStocks()
        { 
            var StocksList = await _context.Stock.Include(d => d.Symbol)
              .Where(d => d.IsActive == true && !d.IsDelete)
                .OrderByDescending(x => x.ClosedAt)
                .OrderByDescending(x => x.CreatedAt) 
              .ToListAsync();


            // create a new object to store the necessary data
            var jsonData = new
            {
                StocksList = StocksList,
              
            };

            // return the JSON data
            return Json(jsonData);
        }


    }
}

//public async Task<IActionResult> GetSingles(int page = 1, int pageSize = 5)
//{
//    var SingleList = await _context.SingleRecommendation.Include(d => d.SingleType).Include(d => d.Symbol)
//        .Where(d => d.IsActive == true && !d.IsDelete)
//        .OrderByDescending(x => x.ClosedAt)
//        .OrderByDescending(x => x.CreatedAt)

//        .Skip((page - 1) * pageSize)
//        .Take(pageSize)
//        .ToListAsync();


//    var jsonData = new
//    {
//        SingleList = SingleList,
//        currentPage = page,
//        totalPages = (int)Math.Ceiling(await _context.SingleRecommendation
//           .Where(d => d.IsActive == true && !d.IsDelete)
//           .CountAsync() / (double)pageSize)
//    };

//    // return the JSON data
//    return Json(jsonData);
//}
//public async Task<IActionResult> GetMulties(int page = 1, int pageSize = 5)
//{

//    var MultiList = await _context.SCRecommendations.Include(d => d.Type).Include(d => d.Symbol).Include(d => d.Side)
//       .Where(d => d.IsActive == true && !d.IsDelete)
//          .OrderByDescending(x => x.ClosedAt)
//        .OrderByDescending(x => x.CreatedAt)
//       .Skip((page - 1) * pageSize)
//       .Take(pageSize)
//       .ToListAsync();
//    // create a new object to store the necessary data
//    var jsonData = new
//    {
//        MultiList = MultiList,
//        currentPage = page,
//        totalPages = (int)Math.Ceiling(await _context.SCRecommendations
//            .Where(d => d.IsActive == true && !d.IsDelete)
//            .CountAsync() / (double)pageSize)
//    };

//    // return the JSON data
//    return Json(jsonData);
//}
//public async Task<IActionResult> GetStocks(int page = 1, int pageSize = 5)
//{
//    var StocksList = await _context.Stock.Include(d => d.Symbol)
//      .Where(d => d.IsActive == true && !d.IsDelete)
//        .OrderByDescending(x => x.ClosedAt)
//        .OrderByDescending(x => x.CreatedAt)
//      .Skip((page - 1) * pageSize)
//      .Take(pageSize)
//      .ToListAsync();


//    // create a new object to store the necessary data
//    var jsonData = new
//    {
//        StocksList = StocksList,
//        currentPage = page,
//        totalPages = (int)Math.Ceiling(await _context.Stock
//            .Where(d => d.IsActive == true && !d.IsDelete)
//            .CountAsync() / (double)pageSize)
//    };

//    // return the JSON data
//    return Json(jsonData);
//}
