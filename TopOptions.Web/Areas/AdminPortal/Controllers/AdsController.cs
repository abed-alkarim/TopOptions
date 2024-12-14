

using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using System.Threading.Tasks;
using  TopOptions.Web.Areas.AdminPortal.Filters;
using TopOptions.Data;
using TopOptions.Infrastructure.Moduls.Ads;
using TopOptions.Models.Auth;
using TopOptions.Models.Const;
using TopOptions.Models.DTOs.Ads;
using TopOptions.Models.DTOs.Helpers; 

namespace TopOptions.Web.Areas.AdminPortal.Controllers
{
    [Area("AdminPortal")]
    public class AdsController : BaseController
    {
        private readonly UserManager<TopOptionsUser> _userManager;
        private readonly IAdsService _AdsService;
        public AdsController(ApplicationDbContext context, IAdsService IAdsService, UserManager<TopOptionsUser> userManager) : base(context)
        {
            _AdsService = IAdsService; 
            _userManager = userManager;
        }

        [HttpPost]
        [NewAuthorise(AppPermission.Ads)]
        public async Task<JsonResult> GetAll(Pagination pagination, Query query)
        {
            var response = await _AdsService.GetAll(pagination, query);
            return Json(response);
        }


        [NewAuthorise(AppPermission.Ads)]
        public IActionResult Index()
        {
            return View();
        }


        [NewAuthorise(AppPermission.Create_Ads)]
        public IActionResult Create()
        {
            return View();
        }


        [HttpPost]
        [NewAuthorise(AppPermission.Create_Ads)]
        public async Task<IActionResult> Create(CreateAdsDto input)
        {
            if (ModelState.IsValid)
            {
               
                await _AdsService.Create(input, UserEmail);
                return CreatedSuccessfully(null, "/AdminPortal/Ads/Index");
            }
            return View(input);
        }


        [NewAuthorise(AppPermission.Update_Ads)]
        public async Task<IActionResult> Edit(int id)
        {
            return View(await _AdsService.Get(id));
        }
        [HttpPost]
        [NewAuthorise(AppPermission.Update_Ads)]
        public async Task<IActionResult> Edit(UpdateAdsDto input)
        {
            if (ModelState.IsValid)
            {
          
                await _AdsService.Update(input, UserEmail);
                return UpdatedSuccessfully(null, "/AdminPortal/Ads/Index");
            }
            return View(input);
        }


        [NewAuthorise(AppPermission.Delete_Ads)]
        public async Task<IActionResult> Delete(int id)
        {
            
            await _AdsService.Delete(id, UserEmail);
            return DeletedSuccessfully(null, "/AdminPortal/Ads/Index");
        }
        [NewAuthorise(AppPermission.Active_Ads)] 
        public async Task<IActionResult> Active(int id)
        {
    
            var isActive = await _AdsService.Active(id, UserEmail);
            return ActivatedSuccessfully(isActive);
        }


        public async Task<IActionResult> List()
        {
            return Ok(await _AdsService.List());
        }
    }
}
