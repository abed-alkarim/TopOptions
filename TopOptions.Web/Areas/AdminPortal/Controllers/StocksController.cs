using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using  TopOptions.Web.Areas.AdminPortal.Filters;
using TopOptions.Data;
using TopOptions.Infrastructure.Moduls.Stock;
using TopOptions.Models.Const;
using TopOptions.Models.DTOs.Helpers;
using TopOptions.Models.DTOs.Stock;

namespace TopOptions.Web.Areas.AdminPortal.Controllers
{
    [Area("AdminPortal")]
    public class StocksController : BaseController
    {
        private readonly IStockService _stocksService;
        public StocksController(ApplicationDbContext context, IStockService IStockService) : base(context)
        {
            _stocksService = IStockService;
        }

        [NewAuthorise(AppPermission.Stock)] 
        [HttpPost]
        public async Task<JsonResult> GetAll(Pagination pagination, Query query)
        {
            var response = await _stocksService.GetAll(pagination, query);
            return Json(response);
        }


        [NewAuthorise(AppPermission.Stocks_Archives)] 
        [HttpPost]
        public async Task<JsonResult> GetAllclosed(Pagination pagination, Query query)
        {
            var response = await _stocksService.GetAllclosed(pagination, query);
            return Json(response);
        }



        [NewAuthorise(AppPermission.Stocks_Archives)] 
        public IActionResult Closed()
        {
            return View();
        } 

        [NewAuthorise(AppPermission.Update_Stock)] 

        public async Task<IActionResult> Close(int id)
        {
            return View(await _stocksService.Get(id));
        }

        [NewAuthorise(AppPermission.Update_Stock)] 
        [HttpPost]
        public async Task<IActionResult> Details(UpdateStockDto dto)
        {
            if (ModelState.IsValid)
            {
                await _stocksService.Close(dto, UserEmail);
                return UpdatedSuccessfully(null, "/AdminPortal/Stocks/Index");
            }
            return ValidationFailedResponse();
        }

        [NewAuthorise(AppPermission.Stock)] 
        public IActionResult Index()
        {
            return View();
        }


        [NewAuthorise(AppPermission.Create_Stock)] 
        public IActionResult Create()
        {
            CreateStockDto model = new CreateStockDto()
            {
                SymbolDrop = _context.Symbol.Select(x => new SelectListItem { Text = x.Name, Value = x.Id.ToString() }).ToList()
            }; 
            return View(model);
        }

        [NewAuthorise(AppPermission.Create_Stock)] 
        [HttpPost]
        public async Task<IActionResult> Create(CreateStockDto input)
        {
            if (ModelState.IsValid)
            { 
                await _stocksService.Create(input, UserEmail);
                return CreatedSuccessfully(null, "/AdminPortal/Stocks/Index");
            }
            return ValidationFailedResponse();
        }

        [NewAuthorise(AppPermission.Update_Stock)]

        public async Task<IActionResult> Edit(int id)
        {
            return View(await _stocksService.Get(id));
        }
        [NewAuthorise(AppPermission.Update_Stock)]
        [HttpPost]
        public async Task<IActionResult> Edit(UpdateStockDto input)
        {
            if (ModelState.IsValid)
            {

                await _stocksService.Update(input, UserEmail);
                return UpdatedSuccessfully(null, "/AdminPortal/Stocks/Index");
            }
            return ValidationFailedResponse();
        }

        [NewAuthorise(AppPermission.Delete_Stock)]  
        public async Task<IActionResult> Delete(int id)
        {

            await _stocksService.Delete(id, UserEmail);
            return DeletedSuccessfully(null, "/AdminPortal/Stocks/index");
        }



        [NewAuthorise(AppPermission.Active_Stock)]

        public async Task<IActionResult> Active(int id)
        {

            var isActive = await _stocksService.Active(id, UserEmail);
            return ActivatedSuccessfully(isActive);
        }


        public async Task<IActionResult> List()
        {
            return Ok(await _stocksService.List());
        }
    }
}
