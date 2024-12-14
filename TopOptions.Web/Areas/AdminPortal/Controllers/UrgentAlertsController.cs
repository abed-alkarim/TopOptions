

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
using TopOptions.Infrastructure.Moduls.UrgentAlerts;
using TopOptions.Models.DTOs.UrgentAlerts;

namespace TopOptions.Web.Areas.AdminPortal.Controllers
{
    [Area("AdminPortal")]
    public class UrgentAlertsController : BaseController
    {
        private readonly IUrgentAlertsService _urgentAlertService;
        public UrgentAlertsController(ApplicationDbContext context, IUrgentAlertsService IAdsService) : base(context)
        {
            _urgentAlertService = IAdsService; 
        }

        [HttpPost]
        //[NewAuthorise(AppPermission.Ads)]
        public async Task<JsonResult> GetAll(Pagination pagination, Query query)
        {
            var response = await _urgentAlertService.GetAll(pagination, query);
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
        public async Task<IActionResult> Create(CreateUrgentAlertDto input)
        {
            if (ModelState.IsValid)
            {
               
                await _urgentAlertService.Create(input, UserEmail);
                return CreatedSuccessfully(null, "/AdminPortal/UrgentAlerts/Index");
            }
            return View(input);
        }


        [NewAuthorise(AppPermission.Update_Ads)]
        public async Task<IActionResult> Edit(int id)
        {
            return View(await _urgentAlertService.Get(id));
        }
        [HttpPost]
        [NewAuthorise(AppPermission.Update_Ads)]
        public async Task<IActionResult> Edit(UpdateUrgentAlertDto input)
        {
            if (ModelState.IsValid)
            {
          
                await _urgentAlertService.Update(input, UserEmail);
                return UpdatedSuccessfully(null, "/AdminPortal/UrgentAlerts/Index");
            }
            return View(input);
        }


        [NewAuthorise(AppPermission.Delete_Ads)]
        public async Task<IActionResult> Delete(int id)
        {
            
            await _urgentAlertService.Delete(id, UserEmail);
            return DeletedSuccessfully(null, "/AdminPortal/UrgentAlerts/Index");
        }
        [NewAuthorise(AppPermission.Active_Ads)] 
        public async Task<IActionResult> Active(int id)
        {
    
            var isActive = await _urgentAlertService.Active(id, UserEmail);
            return ActivatedSuccessfully(isActive);
        }


        public async Task<IActionResult> List()
        {
            return Ok(await _urgentAlertService.List());
        }
    }
}
