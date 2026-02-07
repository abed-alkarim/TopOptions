 
using Microsoft.AspNetCore.Mvc;
using System.Threading.Tasks;
using TopOptions.Data;
using TopOptions.Infrastructure.Moduls.Users;
using TopOptions.Models.ViewModels.User;
using TopOptions.Models.ViewModels.Users;

namespace TopOptions.Web.Areas.AdminPortal.Controllers
{
    [Area("AdminPortal")]
    public class ProfileController : BaseController
    {
        private readonly IUserService _UserService;

        public ProfileController(IUserService userService, ApplicationDbContext context) : base(context)
        {
            _UserService = userService;
        }

        public async Task<IActionResult> Index()
        {
            return View(await _UserService.UserProfile(UserId));
        }
        public async Task<IActionResult> ChangePassword()
        {
            return View(await _UserService.UserProfile(UserId));
        }
        [HttpPost]
        public async Task<IActionResult> Update(UserProfileVm dto)
        {
            if (ModelState.IsValid)
            {
                var result = await _UserService.UpdateProfile(UserId, dto);
                return UpdatedSuccessfully(null, "/profile");
            }
            return ValidationFailedResponse();
        }
        [HttpPost]
        public async Task<IActionResult> ChangePassword(UserProfileVm dto)
        {
            if (ModelState.IsValid)
            {
                var result = await _UserService.ChangePassword(UserId, dto);
                return UpdatedSuccessfully(null, "/profile/ChangePassword");
            }
            return ValidationFailedResponse();
        }
    }
}

