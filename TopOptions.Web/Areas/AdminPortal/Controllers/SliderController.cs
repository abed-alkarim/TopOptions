

using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using System.Threading.Tasks;
using  TopOptions.Web.Areas.AdminPortal.Filters;
using TopOptions.Data;
using TopOptions.Infrastructure.Moduls.Contact;
using TopOptions.Infrastructure.Moduls.Slider;
using TopOptions.Models.Auth;
using TopOptions.Models.Const;
using TopOptions.Models.DTOs.Helpers;
using TopOptions.Models.DTOs.Slider;
 
namespace TopOptions.Web.Areas.AdminPortal.Controllers
{
    [Area("AdminPortal")]
    public class SliderController : BaseController
    {
        private readonly ISliderService _SliderService;
        public SliderController(ApplicationDbContext context, ISliderService ISliderService) : base(context)
        {
            _SliderService = ISliderService; 
        }

		[NewAuthorise(AppPermission.Slider)] 
        [HttpPost]
        public async Task<JsonResult> GetAll(Pagination pagination, Query query)
        {
            var response = await _SliderService.GetAll(pagination, query);
            return Json(response);
        }


        [NewAuthorise(AppPermission.Slider)] 
        public IActionResult Index()
        {
            return View();
        }

        [NewAuthorise(AppPermission.Create_Slider)]

        public IActionResult Create()
        {
            return View();
        }
        [NewAuthorise(AppPermission.Create_Slider)]
        [HttpPost]
        public async Task<IActionResult> Create(CreateSliderDto input)
        {
            if (ModelState.IsValid)
            {
              
                await _SliderService.Create(input, UserEmail);
                return CreatedSuccessfully(null, "/AdminPortal/Slider/index");
            }
            return View(input);
        }

        [NewAuthorise(AppPermission.Update_Slider)] 
        public async Task<IActionResult> Edit(int id)
        {
            return View(await _SliderService.Get(id));
        }


        [NewAuthorise(AppPermission.Update_Slider)] 
        [HttpPost]
        public async Task<IActionResult> Edit(UpdateSliderDto input)
        {
            if (ModelState.IsValid)
            {
                
                await _SliderService.Update(input, UserEmail);
                return UpdatedSuccessfully(null, "/AdminPortal/Slider/index");
            }
            return View(input);
        }


        [NewAuthorise(AppPermission.Delete_Slider)] 
        public async Task<IActionResult> Delete(int id)
        {
            
            await _SliderService.Delete(id, UserEmail);
            return DeletedSuccessfully(null, "/AdminPortal/Slider/index");
        }


        [NewAuthorise(AppPermission.Active_Slider)] 
        public async Task<IActionResult> Active(int id)
        {
          
            var isActive = await _SliderService.Active(id, UserEmail);
            return ActivatedSuccessfully(isActive);
        }


        public async Task<IActionResult> List()
        {
            return Ok(await _SliderService.List());
        }
    }
}
