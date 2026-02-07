 



using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using  TopOptions.Web.Areas.AdminPortal.Filters;
using TopOptions.Data; 
using TopOptions.Infrastructure.Moduls.Recommendations;
using TopOptions.Models.Const;
using TopOptions.Models.DTOs.Helpers;
using TopOptions.Models.DTOs.Plan;
using TopOptions.Models.DTOs.SingleRecommendation; 
using TopOptions.Models.ViewModel.Plan;

namespace TopOptions.Web.Areas.AdminPortal.Controllers
{
	[Area("AdminPortal")]
	public class SingleRecommendationController : BaseController
	{
		private readonly ISingleRecommendations _SingleRecommendations;

		public SingleRecommendationController(ApplicationDbContext context, ISingleRecommendations SingleRecommendations) : base(context)
		{
			_SingleRecommendations = SingleRecommendations;
		}

        [NewAuthorise(AppPermission.Active_SingleRecommendations)] 
		public IActionResult Closed()
		{
			return View();
		}

		[HttpPost]
		[NewAuthorise(AppPermission.SingleRecommendations)]

		public async Task<JsonResult> GetAll(Pagination pagination, Query query)
		{
			var response = await _SingleRecommendations.GetAll(pagination, query);
			return Json(response);
		}
		[HttpPost]
		[NewAuthorise(AppPermission.Active_SingleRecommendations)]

		public async Task<JsonResult> GetAllclosed(Pagination pagination, Query query)
		{
			var response = await _SingleRecommendations.GetAllclosed(pagination, query);
			return Json(response);
		}


		[NewAuthorise(AppPermission.Update_SingleRecommendations)]

		public async Task<IActionResult> Close(int id)
		{
			return View(await _SingleRecommendations.Get(id));
		}

		[HttpPost]
		[NewAuthorise(AppPermission.Update_SingleRecommendations)]
		public async Task<IActionResult> Details(UpdateSingleRecommendationDto dto)
		{
            if (ModelState.IsValid)
            {
                await _SingleRecommendations.Close(dto, UserEmail);
                return UpdatedSuccessfully(null, "/AdminPortal/SingleRecommendation/Index");
            }
            return ValidationFailedResponse();
		}

		  
		public IActionResult Index()
		{
			return View();
		}

		[NewAuthorise(AppPermission.Update_SingleRecommendations)]

		public async Task<IActionResult> Edit(int id)
		{
			return View(await _SingleRecommendations.Get(id));
		}
		 
		[HttpPost]
		[NewAuthorise(AppPermission.Update_SingleRecommendations)]
		public async Task<IActionResult> Edit(UpdateSingleRecommendationDto dto)
		{ 
            if (ModelState.IsValid)
            {
                await _SingleRecommendations.Update(dto, UserEmail);
                return UpdatedSuccessfully(null, "/AdminPortal/SingleRecommendation/Index");
            }
            return ValidationFailedResponse();
		}
  
		[NewAuthorise(AppPermission.Delete_SingleRecommendations)]

		public async Task<IActionResult> Delete(int id)
		{
			await _SingleRecommendations.Delete(id);
			return DeletedSuccessfully();
		}

		[NewAuthorise(AppPermission.Active_SingleRecommendations)]

		public async Task<IActionResult> Active(int id)
		{
			var isActive = await _SingleRecommendations.Active(id);
			return ActivatedSuccessfully(isActive);
		}
		public async Task<IActionResult> List()
		{
			return Ok(await _SingleRecommendations.List());
		}


		[NewAuthorise(AppPermission.Create_SingleRecommendations)] 
		public IActionResult Create()
		{
			CreateSingleRecommendationDto model = new CreateSingleRecommendationDto()
			{
				SymbolDrop = _context.Symbol.Select(x => new SelectListItem { Value = x.Id.ToString(), Text = x.Name }).ToList(),
				TypeDrop = _context.SingleType.Select(x => new SelectListItem { Value = x.Id.ToString(), Text = x.Name }).ToList(),
		
			};

			return View(model);
		}

		[NewAuthorise(AppPermission.Create_SingleRecommendations)] 
		[HttpPost]
		public async Task<IActionResult> Create(CreateSingleRecommendationDto dto)
		{
			if (ModelState.IsValid)
			{ 
				await _SingleRecommendations.Create(dto,UserEmail);
				
				return CreatedSuccessfully(null, "/AdminPortal/SingleRecommendation/Index");
			}
			return ValidationFailedResponse();
		} 
	}
}

