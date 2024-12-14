

using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using System.Threading.Tasks;
using TopOptions.Data;
using TopOptions.Infrastructure.Moduls.Ads;
using TopOptions.Models.Auth;
using TopOptions.Models.DTOs.Ads;
using TopOptions.Models.DTOs.Helpers; 

namespace TopOptions.Web.Areas.AdminPortal.Controllers
{
    [Area("AdminPortal")]
    public class MainSettingController : BaseController
    { 
        private readonly IAdsService _AdsService;
        public MainSettingController(ApplicationDbContext context, IAdsService IAdsService, UserManager<TopOptionsUser> userManager) : base(context)
        {
            _AdsService = IAdsService;  
        }

        [HttpPost]
        public async Task<JsonResult> GetAll(Pagination pagination, Query query)
        {
            var response = await _AdsService.GetAll(pagination, query);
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
        public async Task<IActionResult> Create(CreateAdsDto input)
        {
            if (ModelState.IsValid)
            {
              
                await _AdsService.Create(input, UserEmail);
                return CreatedSuccessfully(null, "/AdminPortal/MainSetting/Index");
            }
            return View(input);
        }
        public async Task<IActionResult> Edit(int id)
        {
            return View(await _AdsService.Get(id));
        }
        [HttpPost]
        public async Task<IActionResult> Edit(UpdateAdsDto input)
        {
            if (ModelState.IsValid)
            {
               
                await _AdsService.Update(input, UserEmail);
                return UpdatedSuccessfully(null, "/AdminPortal/MainSetting/Index");
            }
            return View(input);
        }
        public async Task<IActionResult> Delete(int id)
        {
     
            await _AdsService.Delete(id, UserEmail);
            return DeletedSuccessfully(null, "/AdminPortal/MainSetting/Index");
        }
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
