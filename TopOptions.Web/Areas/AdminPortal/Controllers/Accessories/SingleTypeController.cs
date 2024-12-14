using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using  TopOptions.Web.Areas.AdminPortal.Filters;
using TopOptions.Data;
using TopOptions.Infrastructure.Moduls.Accessories.SingleType;
using TopOptions.Models.Auth;
using TopOptions.Models.Const;
using TopOptions.Models.DTOs;
using TopOptions.Models.DTOs.Accessories; 
using TopOptions.Models.DTOs.Helpers;

namespace TopOptions.Web.Areas.AdminPortal.Controllers
{
    public class SingleTypeController : BaseController
    {
        private readonly UserManager<TopOptionsUser> _userManager;
        private readonly ISingleTypeService _singleTypeService;
        public SingleTypeController(ApplicationDbContext context, ISingleTypeService singleTypeService, UserManager<TopOptionsUser> userManager) : base(context)
        {
            _singleTypeService = singleTypeService;
            _userManager = userManager;
        }

		[NewAuthorise(AppPermission.Accessories)]
        [HttpPost]
        public async Task<JsonResult> GetAll(Pagination pagination, Query query)
        {
            var response = await _singleTypeService.GetAll(pagination, query);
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
                var user = await _userManager.GetUserAsync(HttpContext.User);
                var UserEmail = user.Email;
                await _singleTypeService.Create(input, UserEmail);
                return CreatedSuccessfully(null, "/AdminPortal/SingleType/index");
            }
            return View(input);
        }


        [NewAuthorise(AppPermission.Update_Accessories)]

        public async Task<IActionResult> Edit(int id)
        {
            return View(await _singleTypeService.Get(id));
        }
        [HttpPost]
        [NewAuthorise(AppPermission.Update_Accessories)]

        public async Task<IActionResult> Edit(UpdateAccessoriesDto input)
        {
            if (ModelState.IsValid)
            {
                var user = await _userManager.GetUserAsync(HttpContext.User);
                var UserEmail = user.Email;
                await _singleTypeService.Update(input, UserEmail);
                return UpdatedSuccessfully(null, "/AdminPortal/SingleType/index");
            }
            return View(input);
        }


        [NewAuthorise(AppPermission.Delete_Accessories)] 
        public async Task<IActionResult> Delete(int id)
        {
            var user = await _userManager.GetUserAsync(HttpContext.User);
            var UserEmail = user.Email;
            await _singleTypeService.Delete(id, UserEmail);
            return DeletedSuccessfully(null, "/AdminPortal/SingleType/index");
        }
     
        [NewAuthorise(AppPermission.Active_Accessories)] 
        public async Task<IActionResult> Active(int id)
        {
            var user = await _userManager.GetUserAsync(HttpContext.User);
            var UserEmail = user.Email;
            var isActive = await _singleTypeService.Active(id, UserEmail);
            return ActivatedSuccessfully(isActive);
        }
         
        public async Task<IActionResult> List()
        {
            return Ok(await _singleTypeService.List());
        }
    }
}
