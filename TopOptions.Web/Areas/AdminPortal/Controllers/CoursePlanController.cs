using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using TopOptions.Data;
using TopOptions.Infrastructure.Moduls.Plans;
using TopOptions.Models.Const;
using TopOptions.Models.DTOs.Helpers;
using TopOptions.Models.DTOs.Plan;
using TopOptions.Web.Areas.AdminPortal.Filters;

namespace TopOptions.Web.Areas.AdminPortal.Controllers
{
    [Area("AdminPortal")]
    public class CoursePlanController : BaseController
    {
		private readonly ICoursePlanService _planService;

		public CoursePlanController(ApplicationDbContext context, ICoursePlanService planService) : base(context)
		{
			_planService = planService;
		}

		[HttpPost]
		[NewAuthorise(AppPermission.Plan)]
		public async Task<JsonResult> GetAll(Pagination pagination, Query query)
		{
			var response = await _planService.GetAll(pagination, query);
			return Json(response);
		}


		[NewAuthorise(AppPermission.Plan)]
		public IActionResult Index()
		{
			return View();
		}


		[NewAuthorise(AppPermission.Update_Plan)]
		public async Task<IActionResult> Edit(int id)
		{
			return View(await _planService.Get(id));
		}

		[NewAuthorise(AppPermission.Update_Plan)]
		[HttpPost]
		public async Task<IActionResult> Edit(UpdateCoursePlanDto dto)
		{
            if (ModelState.IsValid)
            {
			    await _planService.Update(dto, UserEmail);
			    return UpdatedSuccessfully(null, "Index");
            }
            return ValidationFailedResponse();
		}



		[NewAuthorise(AppPermission.Delete_Plan)]
		public async Task<IActionResult> Delete(int id)
		{
			await _planService.Delete(id, UserId);
			return DeletedSuccessfully();
		}


		[NewAuthorise(AppPermission.Active_Plan)]
		public async Task<IActionResult> Active(int id)
		{
			var isActive = await _planService.Active(id, UserEmail);
			return ActivatedSuccessfully(isActive);
		}
		public async Task<IActionResult> List()
		{
			return Ok(await _planService.List());
		}


		[NewAuthorise(AppPermission.Create_Plan)]
		public IActionResult Create()
		{ 
			return View();
		}

		[HttpPost]
		[NewAuthorise(AppPermission.Create_Plan)]
		public async Task<IActionResult> Create(CreateCoursePlanDto dto)
		{
			if (ModelState.IsValid)
			{
				await _planService.Create(dto, UserEmail);
				return CreatedSuccessfully(null, "Index");
			}
			return ValidationFailedResponse();
		}



	}
}
