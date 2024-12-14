using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using TopOptions.Data;
using TopOptions.Infrastructure.Moduls.Accessories.Al_Strike;
using TopOptions.Models.Auth;
using TopOptions.Models.DTOs;
using TopOptions.Models.DTOs.Accessories;
using TopOptions.Models.DTOs.Helpers;

namespace TopOptions.Web.Areas.AdminPortal.Controllers
{
    public class StrikeController : BaseController
    {

        private readonly UserManager<TopOptionsUser> _userManager;
        private readonly IStrikeService _strikeService;
        public StrikeController(ApplicationDbContext context, IStrikeService  StrikeService, UserManager<TopOptionsUser> userManager) : base(context)
        {
            _strikeService = StrikeService;
            _userManager = userManager;
        }

        [HttpPost]
        public async Task<JsonResult> GetAll(Pagination pagination, Query query)
        {
            var response = await _strikeService.GetAll(pagination, query);
            return Json(response);
        }
        public IActionResult Index()
        {
            return View();
        }
        public IActionResult Create()
        {
            return View();
        }
        [HttpPost]
        public async Task<IActionResult> Create(CreateAccessoriesDto input)
        {
            if (ModelState.IsValid)
            {
                var user = await _userManager.GetUserAsync(HttpContext.User);
                var UserEmail = user.Email;
                await _strikeService.Create(input, UserEmail);
                return CreatedSuccessfully(null, "/Strike/index");
            }
            return View(input);
        }
        public async Task<IActionResult> Edit(int id)
        {
            return View(await _strikeService.Get(id));
        }
        [HttpPost]
        public async Task<IActionResult> Edit(UpdateAccessoriesDto input)
        {
            if (ModelState.IsValid)
            {
                var user = await _userManager.GetUserAsync(HttpContext.User);
                var UserEmail = user.Email;
                await _strikeService.Update(input, UserEmail);
                return UpdatedSuccessfully(null, "/Strike/index");
            }
            return View(input);
        }
        public async Task<IActionResult> Delete(int id)
        {
            var user = await _userManager.GetUserAsync(HttpContext.User);
            var UserEmail = user.Email;
            await _strikeService.Delete(id, UserEmail);
            return DeletedSuccessfully(null, "/Strike/index");
        }
        public async Task<IActionResult> Active(int id)
        {
            var user = await _userManager.GetUserAsync(HttpContext.User);
            var UserEmail = user.Email;
            var isActive = await _strikeService.Active(id, UserEmail);
            return ActivatedSuccessfully(isActive);
        }

        public async Task<IActionResult> List()
        {
            return Ok(await _strikeService.List());
        }
    }
}
