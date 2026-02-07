using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using  TopOptions.Web.Areas.AdminPortal.Filters;
using TopOptions.Data;
using TopOptions.Infrastructure.Moduls.Accessories.Symobl;
using TopOptions.Models.Const;
using TopOptions.Models.DTOs;
using TopOptions.Models.DTOs.Accessories;
using TopOptions.Models.DTOs.Helpers;

namespace TopOptions.Web.Areas.AdminPortal.Controllers
{
    public class SymbolController : BaseController
    {
        private readonly ISymoblService _symbolService;
        public SymbolController(ApplicationDbContext context, ISymoblService SymbolService) : base(context)
        {
            _symbolService = SymbolService;
        }

        [NewAuthorise(AppPermission.Accessories)]
        [HttpPost]
        public async Task<JsonResult> GetAll(Pagination pagination, Query query)
        {
            var response = await _symbolService.GetAll(pagination, query);
            return Json(response);
        }

        [NewAuthorise(AppPermission.Accessories)] 
        public IActionResult Index()
        {
            return View();
        }


        [NewAuthorise(AppPermission.Create_Accessories)] 
        public IActionResult Create()
        {
            return View();
        }
        [HttpPost]
        [NewAuthorise(AppPermission.Create_Accessories)]

        public async Task<IActionResult> Create(CreateAccessoriesDto input)
        {
            if (ModelState.IsValid)
            {
                await _symbolService.Create(input, UserEmail);
                return CreatedSuccessfully(null, "/AdminPortal/Symbol/Index");
            }
            return ValidationFailedResponse();
        }

        [NewAuthorise(AppPermission.Update_Accessories)] 
        public async Task<IActionResult> Edit(int id)
        {
            return View(await _symbolService.Get(id));
        }


        [NewAuthorise(AppPermission.Update_Accessories)] 
        [HttpPost]
        public async Task<IActionResult> Edit(UpdateAccessoriesDto input)
        {
            if (ModelState.IsValid)
            {
                await _symbolService.Update(input, UserEmail);
                return UpdatedSuccessfully(null, "/AdminPortal/Symbol/Index");
            }
            return ValidationFailedResponse();
        }
       
        [NewAuthorise(AppPermission.Delete_Accessories)] 
        public async Task<IActionResult> Delete(int id)
        {
            await _symbolService.Delete(id, UserEmail);
            return DeletedSuccessfully(null, "/AdminPortal/Symbol/index");
        }



        [NewAuthorise(AppPermission.Active_Accessories)] 
        public async Task<IActionResult> Active(int id)
        {
            var isActive = await _symbolService.Active(id, UserEmail);
            return ActivatedSuccessfully(isActive);
        }

        public async Task<IActionResult> List()
        {
            return Ok(await _symbolService.List());
        }
    }
}
