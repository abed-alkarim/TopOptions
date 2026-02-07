using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using  TopOptions.Web.Areas.AdminPortal.Filters;
using TopOptions.Data;
using TopOptions.Infrastructure.Moduls.Recommendations;
using TopOptions.Models.Const;
using TopOptions.Models.DTOs.Helpers;
using TopOptions.Models.DTOs.NewRecommendationsDto;

namespace TopOptions.Web.Areas.AdminPortal.Controllers
{
	[Area("AdminPortal")]
	public class StrategicRecommendationController : BaseController
    {
		private readonly IStrategicRecommendationService _StrategicRecommendationService;

		public StrategicRecommendationController(ApplicationDbContext context, IStrategicRecommendationService StrategicRecommendationService) : base(context)
		{
			_StrategicRecommendationService = StrategicRecommendationService;
		}


        [NewAuthorise(AppPermission.MultiRecommendations_Archives)] 
		public IActionResult Closed()
		{
			return View();
		}

        [NewAuthorise(AppPermission.StrategicRecommendations)] 
		[HttpPost]
		public async Task<JsonResult> GetAll(Pagination pagination, Query query)
		{
			var response = await _StrategicRecommendationService.GetAll(pagination, query);
			return Json(response);
		}


		[HttpPost]
		[NewAuthorise(AppPermission.MultiRecommendations_Archives)] 
		public async Task<JsonResult> GetAllclosed(Pagination pagination, Query query)
		{
			var response = await _StrategicRecommendationService.GetAllclosed(pagination, query);
			return Json(response);
		}


		[NewAuthorise(AppPermission.StrategicRecommendations)] 
		public IActionResult Index()
		{
			return View();
		}


		[NewAuthorise(AppPermission.Update_StrategicRecommendations)] 
		public async Task<IActionResult> Close(int id)
		{
			return View(await _StrategicRecommendationService.Get(id));
		}

		[NewAuthorise(AppPermission.Update_StrategicRecommendations)] 
		[HttpPost]
		public async Task<IActionResult> Details(UpdateCRecommendationsDto dto)
		{
            if (ModelState.IsValid)
            {
                await _StrategicRecommendationService.Close(dto, UserEmail);
                return UpdatedSuccessfully(null, "/AdminPortal/StrategicRecommendation/Index");
            }
            return ValidationFailedResponse();
		}



		[NewAuthorise(AppPermission.Update_StrategicRecommendations)]

		public async Task<IActionResult> Edit(int id)
		{
			return View(await _StrategicRecommendationService.Get(id));
		}

		[NewAuthorise(AppPermission.Update_StrategicRecommendations)] 
		[HttpPost]
		public async Task<IActionResult> Edit(UpdateCRecommendationsDto dto)
		{
            if (ModelState.IsValid)
            {
                await _StrategicRecommendationService.Update(dto, UserEmail);
                return UpdatedSuccessfully(null, "/AdminPortal/StrategicRecommendation/Index");
            }
            return ValidationFailedResponse();
		}

		[NewAuthorise(AppPermission.Delete_StrategicRecommendations)]

		public async Task<IActionResult> Delete(int id)
        {
            await _StrategicRecommendationService.Delete(id, UserEmail);
            return DeletedSuccessfully();
        }
        [NewAuthorise(AppPermission.Active_StrategicRecommendations)]

		public async Task<IActionResult> Active(int id)
		{
			var isActive = await _StrategicRecommendationService.Active(id, UserEmail);
			return ActivatedSuccessfully(isActive);
		}
		public async Task<IActionResult> List()
		{
			return Ok(await _StrategicRecommendationService.List());
		}


		[NewAuthorise(AppPermission.Create_StrategicRecommendations)]

		public IActionResult Create()
        {
            CreateCRecommendationsDto model = new CreateCRecommendationsDto()
            {
                SymbolDrop = _context.Symbol.Select(x => new SelectListItem { Value = x.Id.ToString(), Text = x.Name }).ToList(),
                SingleTypeDrop = _context.SingleType.Select(x => new SelectListItem { Value = x.Id.ToString(), Text = x.Name }).ToList(),
                TypeDrop = _context.Type.Select(x => new SelectListItem { Value = x.Id.ToString(), Text = x.Name }).ToList(),
                SideDrop = _context.Side.Select(x => new SelectListItem { Value = x.Id.ToString(), Text = x.Name }).ToList(),
				 
            };

            return View(model);
		}
		[NewAuthorise(AppPermission.Create_StrategicRecommendations)]

		[HttpPost]
		public async Task<IActionResult> Create(CreateCRecommendationsDto dto)
		{
			if (ModelState.IsValid)
			{
				await _StrategicRecommendationService.Create(dto, UserEmail);

				return CreatedSuccessfully(null, "/AdminPortal/StrategicRecommendation/Index");
			}
			return ValidationFailedResponse();
		}
	}
}
