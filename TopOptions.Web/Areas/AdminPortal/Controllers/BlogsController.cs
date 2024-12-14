



using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Collections.Generic;
using System.Threading.Tasks;
using  TopOptions.Web.Areas.AdminPortal.Filters;
using TopOptions.Data;
using TopOptions.Infrastructure.Moduls.Image;
using TopOptions.Models.Const;
using TopOptions.Models.DTOs.Helpers;
using TopOptions.Infrastructure.Moduls.Blog;
using TopOptions.Models.DTOs.Blog;

namespace TopOptions.Web.Areas.AdminPortal.Controllers
{
	[Area("AdminPortal")]
	public class BlogsController : BaseController
	{
		private readonly IBlogService _blogService;
		private readonly IImageService _ImageService;

		public BlogsController(ApplicationDbContext context, IImageService IImageService, IBlogService blogService) : base(context)
		{
			_blogService = blogService;
			_ImageService = IImageService;
		}

		[HttpPost]
		[NewAuthorise(AppPermission.Analysis)]
		public async Task<JsonResult> GetAll(Pagination pagination, Query query)
		{
			var response =  await _blogService.GetAll(pagination, query);
			return Json(response);
		}

		[NewAuthorise(AppPermission.Analysis)]
		public IActionResult Index()
		{
			return View();
		}


		[NewAuthorise(AppPermission.Update_Analysis)]
		public async Task<IActionResult> Edit(int id)
		{ 
				return View(await _blogService.Get(id)); 
		}
		 
		[HttpPost]
		[NewAuthorise(AppPermission.Update_Analysis)]

		public async Task<IActionResult> Edit(UpdateBlogDto dto)
		{
			if (ModelState.IsValid)
			{
				await _blogService.Update(dto, UserEmail);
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
			await _blogService.Delete(id, UserId);
			return DeletedSuccessfully();
		}


		[NewAuthorise(AppPermission.Active_Analysis)]
		public async Task<IActionResult> Active(int id)
		{
			var isActive = await _blogService.Active(id, UserEmail);
			return ActivatedSuccessfully(isActive);
		}
		public async Task<IActionResult> List()
		{
			return Ok(await _blogService.List());
		}

		public IActionResult Create()
		{ 
			return View();
		}

		[HttpPost]
		[NewAuthorise(AppPermission.Create_Analysis)]

		public async Task<IActionResult> Create(CreateBlogDto dto)
		{
			if (ModelState.IsValid)
			{ 
				await _blogService.Create(dto,UserEmail);
				
				return RedirectToAction("Index"); 
			}
			return View(dto);
		}


	 

	}
}

