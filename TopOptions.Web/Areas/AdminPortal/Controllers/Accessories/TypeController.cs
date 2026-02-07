using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using  TopOptions.Web.Areas.AdminPortal.Filters;
using TopOptions.Data;
using TopOptions.Infrastructure.Moduls.Accessories.StrategicType;
using TopOptions.Models.Const;
using TopOptions.Models.DTOs;
using TopOptions.Models.DTOs.Accessories;
using TopOptions.Models.DTOs.Helpers;

namespace TopOptions.Web.Areas.AdminPortal.Controllers
{
    public class TypeController : BaseController
    {
        private readonly ITypeService _typeService;
        public TypeController(ApplicationDbContext context, ITypeService typeService) : base(context)
        {
            _typeService = typeService;
        }

        [HttpPost]
        [NewAuthorise(AppPermission.Accessories)]

        public async Task<JsonResult> GetAll(Pagination pagination, Query query)
        {
            var response = await _typeService.GetAll(pagination, query);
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
        [NewAuthorise(AppPermission.Create_Accessories)] 
        [HttpPost]
        public async Task<IActionResult> Create(CreateAccessoriesDto input)
        {
            if (ModelState.IsValid)
            {
                await _typeService.Create(input, UserEmail);
                return CreatedSuccessfully(null, "/AdminPortal/Type/Index");
            }
            return ValidationFailedResponse();
        }


        [NewAuthorise(AppPermission.Update_Accessories)] 
        public async Task<IActionResult> Edit(int id)
        {
            return View(await _typeService.Get(id));
        }
        [HttpPost]
        [NewAuthorise(AppPermission.Update_Accessories)]

        public async Task<IActionResult> Edit(UpdateAccessoriesDto input)
        {
            if (ModelState.IsValid)
            {
                await _typeService.Update(input, UserEmail);
                return UpdatedSuccessfully(null, "/AdminPortal/Type/Index");
            }
            return ValidationFailedResponse();
        }



        [NewAuthorise(AppPermission.Delete_Accessories)]
        public async Task<IActionResult> Delete(int id)
        {
            await _typeService.Delete(id, UserEmail);
            return DeletedSuccessfully(null, "/AdminPortal/Type/index");
        }



        [NewAuthorise(AppPermission.Active_Accessories)] 
        public async Task<IActionResult> Active(int id)
        {
            var isActive = await _typeService.Active(id, UserEmail);
            return ActivatedSuccessfully(isActive);
        }

        public async Task<IActionResult> List()
        {
            return Ok(await _typeService.List());
        }
    }
}
