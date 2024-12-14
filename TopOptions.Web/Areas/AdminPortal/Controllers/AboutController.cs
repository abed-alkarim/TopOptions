

using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using System.Threading.Tasks;
using  TopOptions.Web.Areas.AdminPortal.Filters;
using TopOptions.Data;
using TopOptions.Infrastructure.Moduls.Ads;
using TopOptions.Infrastructure.Moduls.HomePage;
using TopOptions.Models.Auth;
using TopOptions.Models.Const;
using TopOptions.Models.DTOs.Ads;
using TopOptions.Models.DTOs.Helpers;
using TopOptions.Models.DTOs.Home_Page;
using TopOptions.Models.Enums;

namespace TopOptions.Web.Areas.AdminPortal.Controllers
{
    [Area("AdminPortal")]
    public class AboutController : BaseController
    { 
        private readonly IHomePageService _homePageService;
        public AboutController(ApplicationDbContext context, IHomePageService HomePageService) : base(context)
        {
            _homePageService = HomePageService; 
        }

        [HttpPost] 
        public async Task<JsonResult> GetAll(Pagination pagination, Query query)
        {
            var response = await _homePageService.GetAll(pagination, query, PageType.About);
            return Json(response);
        }


        [NewAuthorise(AppPermission.GeneralSettings)]
        public IActionResult Index()
        {
            return View();
        }


        //[NewAuthorise(AppPermission.Update_RoleGeneralSettings)]
        //public IActionResult Create()
        //{
        //    return View();
        //}


        //[HttpPost]

        //public async Task<IActionResult> Create( HomePageDto input)
        //{
        //    if (ModelState.IsValid)
        //    {

        //        await _homePageService.Create(input, PageType.About);
        //        return CreatedSuccessfully(null, "/About/index");
        //    }
        //    return View(input);
        //}



        [NewAuthorise(AppPermission.Update_GeneralSettings)] 
        public async Task<IActionResult> Edit()
        {
            return View(await _homePageService.Get( PageType.About));
        }
        [HttpPost]
        [NewAuthorise(AppPermission.Update_GeneralSettings)]

        public async Task<IActionResult> Edit(HomePageDto input)
        {
            if (ModelState.IsValid)
            {
                
                await _homePageService.Update(input, PageType.About);
                return RedirectToAction("Index");
            }
            return View(input);
        }
     
        
        public async Task<IActionResult> Delete(int id)
        {
           
            await _homePageService.Delete(id);
            return DeletedSuccessfully(null, "/AdminPortal/About/Index");
        }
        public async Task<IActionResult> Active(int id)
        {
          
            var isActive = await _homePageService.Active(id);
            return ActivatedSuccessfully(isActive);
        }


        public async Task<IActionResult> List()
        {
            return Ok(await _homePageService.List(PageType.About));
        }
    }
}
