



using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Collections.Generic;
using System.Threading.Tasks;
using  TopOptions.Web.Areas.AdminPortal.Filters;
using TopOptions.Data;
using TopOptions.Infrastructure.Moduls.Plans;
using TopOptions.Models.Const;
using TopOptions.Models.DTOs.Helpers;
using TopOptions.Models.DTOs.Plan;  
using TopOptions.Models.ViewModel.Plan;

namespace TopOptions.Web.Areas.AdminPortal.Controllers
{
	[Area("AdminPortal")]
	public class PlansController : BaseController
	{
		private readonly IPlanService _planService;

		public PlansController(ApplicationDbContext context, IPlanService planService) : base(context)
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
		public async Task<IActionResult> Edit( PlanViewModel dto)
		{ 
            if (ModelState.IsValid)
            {
                await _planService.Update(dto);
                return UpdatedSuccessfully(null, "/AdminPortal/Plans/Index");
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
			var viewModel = new PlanViewModel
			{
				Plan = new PlanDto(),
				PlanFeatures = new List<PlanFeatrueDto>()
			};

			return View(viewModel);
		}

		[HttpPost]
		[NewAuthorise(AppPermission.Create_Plan)] 
		public async Task<IActionResult> Create(PlanViewModel dto)
		{
			if (ModelState.IsValid)
			{ 
				await _planService.Create(dto);
				return CreatedSuccessfully(null, "/AdminPortal/Plans/Index");
			}
			return ValidationFailedResponse();
		}


	 

	}
}

