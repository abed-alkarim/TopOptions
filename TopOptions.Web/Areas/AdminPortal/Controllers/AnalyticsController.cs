



using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Collections.Generic;
using System.Threading.Tasks;
using  TopOptions.Web.Areas.AdminPortal.Filters;
using TopOptions.Data;
using TopOptions.Infrastructure.Moduls.Analytics;
using TopOptions.Infrastructure.Moduls.Image;
using TopOptions.Infrastructure.Moduls.Plans;
using TopOptions.Models.Const;
using TopOptions.Models.DTOs.Analysis;
using TopOptions.Models.DTOs.Helpers;
using TopOptions.Models.DTOs.Plan;
using TopOptions.Models.ViewModel.Analytics;
using TopOptions.Models.ViewModel.Plan;

namespace TopOptions.Web.Areas.AdminPortal.Controllers
{
	[Area("AdminPortal")]
	public class AnalyticsController : BaseController
	{
		private readonly IAnalyticsService _analyticsService;
		private readonly IImageService _ImageService;

		public AnalyticsController(ApplicationDbContext context, IImageService IImageService, IAnalyticsService  analyticsService) : base(context)
		{
			_analyticsService = analyticsService;
			_ImageService = IImageService;
		}

		[HttpPost]
		[NewAuthorise(AppPermission.Analysis)]
		public async Task<JsonResult> GetAll(Pagination pagination, Query query)
		{
			var response =  await _analyticsService.GetAll(pagination, query);
			return Json(response);
		}

		[NewAuthorise(AppPermission.Analysis)]
		public IActionResult Index()
		{
			return View();
		}

		public async Task<IActionResult> Details(int id)
		{
			return View(await _analyticsService.Details(id));
		}

		[NewAuthorise(AppPermission.Update_Analysis)]
		public async Task<IActionResult> Edit(int id)
		{ 
				return View(await _analyticsService.Get(id)); 
		}
		 
		[HttpPost]
		[NewAuthorise(AppPermission.Update_Analysis)]

		public async Task<IActionResult> Edit(UpdateAnalysisDto dto)
		{
			if (ModelState.IsValid)
			{
				await _analyticsService.Update(dto, UserEmail);
				return RedirectToAction("Index");
            }
            else
            {
				return View();

			}
		}

		[NewAuthorise(AppPermission.Delete_Analysis)] 
		public async Task<IActionResult> Delete(int id)
		{
			await _analyticsService.Delete(id, UserId);
			return DeletedSuccessfully();
		}


		[NewAuthorise(AppPermission.Active_Analysis)]
		public async Task<IActionResult> Active(int id)
		{
			var isActive = await _analyticsService.Active(id, UserEmail);
			return ActivatedSuccessfully(isActive);
		}
		public async Task<IActionResult> List()
		{
			return Ok(await _analyticsService.List());
		}

		public IActionResult Create()
		{ 
			return View();
		}

		[HttpPost]
		[NewAuthorise(AppPermission.Create_Analysis)]

		public async Task<IActionResult> Create(CreateAnalysisDto dto)
		{
			if (ModelState.IsValid)
			{ 
				await _analyticsService.Create(dto,UserEmail);
				
				return RedirectToAction("Index"); 
			}
			return View(dto);
		}


	 

	}
}

