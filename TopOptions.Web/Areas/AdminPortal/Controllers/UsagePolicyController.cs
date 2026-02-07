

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
    public class UsagePolicyController : BaseController
    {
        private readonly IHomePageService _homePageService;
        public UsagePolicyController(ApplicationDbContext context, IHomePageService HomePageService) : base(context)
        {
            _homePageService = HomePageService;
        }

        [HttpPost]
        public async Task<JsonResult> GetAll(Pagination pagination, Query query)
        {
            var response = await _homePageService.GetAll(pagination, query, PageType.PrivacyPolicy);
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
        public async Task<IActionResult> Create(HomePageDto input)
        {
            if (ModelState.IsValid)
            {

                await _homePageService.Create(input, PageType.UsagePolicy);
                return CreatedSuccessfully(null, "/AdminPortal/UsagePolicy/Index");
            }
            return ValidationFailedResponse();
        }


        [NewAuthorise(AppPermission.Update_GeneralSettings)]
        public async Task<IActionResult> Edit()
        {
            return View(await _homePageService.Get( PageType.UsagePolicy));
        }

        [HttpPost]
        [NewAuthorise(AppPermission.Update_GeneralSettings)]
        public async Task<IActionResult> Edit(HomePageDto input)
        {
            if (ModelState.IsValid)
            {

                await _homePageService.Update(input, PageType.UsagePolicy);
                return UpdatedSuccessfully(null, "/AdminPortal/UsagePolicy/Index");
            }
            return ValidationFailedResponse();
        }
        public async Task<IActionResult> Delete(int id)
        {

            await _homePageService.Delete(id);
            return DeletedSuccessfully(null, "/AdminPortal/UsagePolicy/Index");
        }
        public async Task<IActionResult> Active(int id)
        {

            var isActive = await _homePageService.Active(id);
            return ActivatedSuccessfully(isActive);
        }


        public async Task<IActionResult> List()
        {
            return Ok(await _homePageService.List(PageType.PrivacyPolicy));
        }
    }
}
