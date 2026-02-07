 
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using System.Linq;
using System.Threading.Tasks;
using  TopOptions.Web.Areas.AdminPortal.Filters;
using TopOptions.Data;
using TopOptions.Infrastructure.Moduls.Users;
using TopOptions.Models.Const;
using TopOptions.Models.DTOs.Helpers;
using TopOptions.Models.DTOs.User;
using TopOptions.Models.Enums;
using TopOptions.Infrastructure.Moduls.TapPayments;
 
using System.IO; 
using TopOptions.Models.ViewModels.User;
using System.Collections.Generic;

namespace TopOptions.Web.Areas.AdminPortal.Controllers
{
    [Area("AdminPortal")]
    public class UserController : BaseController
    {
        private readonly IUserService _UserService;
        private readonly UserType type;
        private readonly ITapPaymentService _tapPaymentService;

        public UserController(IUserService userService , ITapPaymentService tapPaymentService, ApplicationDbContext context) : base(context)
        {
            _UserService = userService;
            type = UserType.Client;
            _tapPaymentService = tapPaymentService;
        }
		[NewAuthorise(AppPermission.Users)] 
        [HttpPost]
        public async Task<JsonResult> GetAll(Pagination pagination , Query query)
        {
            var response = await _UserService.GetAll(pagination, false, query);
            return Json(response);
        }
        public IActionResult Index()
        {
            return View();
        } 
        [NewAuthorise(AppPermission.Create_Users)] 
        public IActionResult Create()
        {
            TopOptions.Models.DTOs.User.CreateUserDto model = new CreateUserDto()
            {
                RoleDrop = _context.Role.Select(s => new SelectListItem { Value = s.Id.ToString(), Text = s.NameEn }).ToList()
            };
            return View(model);
        }
        [HttpPost]
        [NewAuthorise(AppPermission.Create_Users)] 
        public async Task<IActionResult> Create(CreateUserDto input)
        {
            if (ModelState.IsValid)
            {
                await _UserService.Create(input, type, UserEmail); 
                return CreatedSuccessfully(null, "/AdminPortal/User");
            }
            return ValidationFailedResponse();
        }


        public async Task<IActionResult> Details(string id)
        {
            return View(await _UserService.Details(id));
        }


        public async Task<IActionResult> UpgradeUser(string id)
        {
            return View(await _UserService.GetForProductPlan(id));
        }
        [HttpPost]
        public async Task<IActionResult> UpgradeUser(UpgradeProductDto input)
        {
            if (ModelState.IsValid)
            {
                await _tapPaymentService.UpgradeProduct(input, UserEmail);
                return UpdatedSuccessfully();
            }
            return ValidationFailedResponse();
        }

        public async Task<IActionResult> UpgradeCoursePlanUser(string id)
        {
            return View(await _UserService.GetForCoursePlan(id));
        }
        [HttpPost]
        public async Task<IActionResult> UpgradeCoursePlanUser(UpgradeCourseDto input)
        {
            if (ModelState.IsValid)
            {

                await _tapPaymentService.UpgradeCourse(input, UserEmail);
                return UpdatedSuccessfully();
            }
            return ValidationFailedResponse();
        }

        public async Task<IActionResult> UpdateUserPlan(string id)
        {
            return View(await _UserService.GetForProductPlan(id));
        }
        [HttpPost]
        public async Task<IActionResult> UpdateUserPlan(UpgradeProductDto input)
        {
            if (ModelState.IsValid)
            {
                await _tapPaymentService.UpdateProduct(input, UserEmail);
                return UpdatedSuccessfully();
            }
            return ValidationFailedResponse();
        }

        public async Task<IActionResult> UpdateUserCoursePlan(string id)
        {
            return View(await _UserService.GetForCoursePlan(id));
        }
        [HttpPost]
        public async Task<IActionResult> UpdateUserCoursePlan(UpgradeCourseDto input)
        {
            if (ModelState.IsValid)
            {
                await _tapPaymentService.UpdateCourse(input, UserEmail);
                return UpdatedSuccessfully();
            }
            return ValidationFailedResponse();
        }













        [NewAuthorise(AppPermission.Update_Users)] 
        public async Task<IActionResult> Edit(string id)
        {
            return View(await _UserService.Get(id));
        }
        [NewAuthorise(AppPermission.Update_Users)] 
        [HttpPost]
        public async Task<IActionResult> Edit(UpdateUserDto input)
        {
            if (ModelState.IsValid)
            {
                await _UserService.Update(input, type, UserEmail);
                return UpdatedSuccessfully();
            }
            return ValidationFailedResponse();
        }

        [NewAuthorise(AppPermission.Active_Users)] 
        public async Task<IActionResult> Active(string id)
        {
            var isActive = await _UserService.Active(id,  UserEmail);
            return ActivatedSuccessfully(isActive);
        }

   

        public async Task<IActionResult> DeleteUserCoursePlan(string id)
        {  
                await _tapPaymentService.DeleteUserCoursePlan(id, UserEmail);
                return DeletedPlanSuccessfully(null, "/User/Index"); 
        }


        public async Task<IActionResult> DeleteUserProductPlan(string id)
        { 
                await _tapPaymentService.DeleteUserProductPlan(id, UserEmail);
                return DeletedPlanSuccessfully(null, "/User/Index");
        }
         

        [NewAuthorise(AppPermission.Delete_Users)] 
        public async Task<IActionResult> Delete(string id)
        {
            await _UserService.Delete(id, UserEmail);
            return DeletedSuccessfully();
        }
    }
}



//public async Task<IActionResult> UpgradeUser(string id)
//{
//    return View(await _UserService.GetForPlan(id));
//}
//[HttpPost]
//public async Task<IActionResult> UpgradeUser(UpgradeUserDto input)
//{
//    if (ModelState.IsValid)
//    {
//        await _tapPaymentService.UpgradeUserPlans(input, UserEmail);
//        return RedirectToAction("Index");

//    }
//    return View(input);
//}

//public async Task<IActionResult> UpgradeCoursePlanUser(string id)
//{
//    return View(await _UserService.GetForPlan(id));
//}
//[HttpPost]
//public async Task<IActionResult> UpgradeCoursePlanUser(UpgradeUserDto input)
//{
//    if (ModelState.IsValid)
//    {

//        await _tapPaymentService.UpgradeUserPlans(input, UserEmail);
//        return RedirectToAction("Index");
//    }
//    return View(input);
//}

//public async Task<IActionResult> UpdateUserPlan(string id)
//{
//    return View(await _UserService.GetForPlan(id));
//}
//[HttpPost]
//public async Task<IActionResult> UpdateUserPlan(UpgradeUserDto input)
//{
//    if (ModelState.IsValid)
//    {
//        await _tapPaymentService.UpdateUserPlans(input, UserEmail);
//        return RedirectToAction("Index");
//    }
//    return View(input);
//}

//public async Task<IActionResult> UpdateUserCoursePlan(string id)
//{
//    return View(await _UserService.GetForPlan(id));
//}
//[HttpPost]
//public async Task<IActionResult> UpdateUserCoursePlan(UpgradeUserDto input)
//{
//    if (ModelState.IsValid)
//    {
//        await _tapPaymentService.UpdateUserPlans(input, UserEmail);
//        return RedirectToAction("Index");
//    }
//    return View(input);
//}
