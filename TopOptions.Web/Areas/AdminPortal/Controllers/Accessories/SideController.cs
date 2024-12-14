using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using  TopOptions.Web.Areas.AdminPortal.Filters;
using TopOptions.Data;
using TopOptions.Infrastructure.Moduls.Accessories.Side;
using TopOptions.Models.Auth;
using TopOptions.Models.Const;
using TopOptions.Models.DTOs;
using TopOptions.Models.DTOs.Accessories;
using TopOptions.Models.DTOs.Helpers;

namespace TopOptions.Web.Areas.AdminPortal.Controllers
{
    public class SideController : BaseController
    {

        private readonly UserManager<TopOptionsUser> _userManager;
        private readonly ISideService _SideService;
        public SideController(ApplicationDbContext context, ISideService  SideService, UserManager<TopOptionsUser> userManager) : base(context)
        {
            _SideService = SideService;
            _userManager = userManager;
        }

		[NewAuthorise(AppPermission.Accessories)]
        [HttpPost]
        public async Task<JsonResult> GetAll(Pagination pagination, Query query)
        {
            var response = await _SideService.GetAll(pagination, query);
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
                var user = await _userManager.GetUserAsync(HttpContext.User);
                var UserEmail = user.Email;
                await _SideService.Create(input, UserEmail);
                return CreatedSuccessfully(null, "/AdminPortal/Side/Index");
            }
            return View(input);
        }



        [NewAuthorise(AppPermission.Update_Accessories)] 
        public async Task<IActionResult> Edit(int id)
        {
            return View(await _SideService.Get(id));
        }


        [NewAuthorise(AppPermission.Update_Accessories)]
        [HttpPost]
        public async Task<IActionResult> Edit(UpdateAccessoriesDto input)
        {
            if (ModelState.IsValid)
            {
                var user = await _userManager.GetUserAsync(HttpContext.User);
                var UserEmail = user.Email;
                await _SideService.Update(input, UserEmail);
                return UpdatedSuccessfully(null, "/AdminPortal/Side/Index");
            }
            return View(input);
        }


        [NewAuthorise(AppPermission.Delete_Accessories)] 
        public async Task<IActionResult> Delete(int id)
        {
            var user = await _userManager.GetUserAsync(HttpContext.User);
            var UserEmail = user.Email;
            await _SideService.Delete(id, UserEmail);
            return DeletedSuccessfully(null, "/AdminPortal/Side/Index");
        }


        [NewAuthorise(AppPermission.Active_Accessories)] 
        public async Task<IActionResult> Active(int id)
        {
            var user = await _userManager.GetUserAsync(HttpContext.User);
            var UserEmail = user.Email;
            var isActive = await _SideService.Active(id, UserEmail);
            return ActivatedSuccessfully(isActive);
        }

        public async Task<IActionResult> List()
        {
            return Ok(await _SideService.List());
        }
    }
}
