using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using  TopOptions.Web.Areas.AdminPortal.Filters;
using TopOptions.Data;
using TopOptions.Infrastructure.Moduls.FAQ;
using TopOptions.Models.Const;
using TopOptions.Models.DTOs.Helpers;
using TopOptions.Models.DTOs.TopOptionSetting;

namespace TopOptions.Web.Areas.AdminPortal.Controllers
{
    [Area("AdminPortal")]
    public class FaqController : BaseController
    {
        private readonly IFAQService _FAQService;
        public FaqController(IFAQService FAQService, ApplicationDbContext context) : base(context)
        {
            _FAQService = FAQService;
        }
        [HttpPost]
        [NewAuthorise(AppPermission.FAQ)]
        public async Task<JsonResult> GetAll(Pagination pagination, Query query)
        {
            var response = await _FAQService.GetAll(pagination, query);
            return Json(response);
        }

        [NewAuthorise(AppPermission.FAQ)] 
        public IActionResult Index()
        {
            return View();
        }

        [NewAuthorise(AppPermission.Create_FAQ)]
        public IActionResult Create()
        {
            return View();
        }
        [HttpPost]
        [NewAuthorise(AppPermission.Create_FAQ)]
        public async Task<IActionResult> Create(CreateFAQDto input)
        {
            if (ModelState.IsValid)
            {
                await _FAQService.Create(input, UserEmail);
                return CreatedSuccessfully();
            }
            return ValidationFailedResponse();
        }

        [NewAuthorise(AppPermission.Update_FAQ)]
        public async Task<IActionResult> Edit(int id)
        {
            return View(await _FAQService.Get(id));
        }
        [HttpPost]
        [NewAuthorise(AppPermission.Update_FAQ)]
        public async Task<IActionResult> Edit(UpdateFAQDto input)
        {
            if (ModelState.IsValid)
            {
                await _FAQService.Update(input, UserEmail);
                return UpdatedSuccessfully();
            }
            return ValidationFailedResponse();
        }


        [NewAuthorise(AppPermission.Delete_FAQ)]
        public async Task<IActionResult> Delete(int id)
        {
            await _FAQService.Delete(id, UserEmail);
            return DeletedSuccessfully();
        }


        [NewAuthorise(AppPermission.Active_FAQ)] 
        public async Task<IActionResult> Active(int id)
        {
            var isActive = await _FAQService.Active(id, UserEmail);
            return ActivatedSuccessfully(isActive);
        }
        //public async Task<IActionResult> List()
        //{
        //    return Ok(await _FAQService.List());
        //}
    }
}
