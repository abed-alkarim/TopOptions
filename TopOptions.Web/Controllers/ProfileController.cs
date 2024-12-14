 
using Microsoft.AspNetCore.Mvc;
using System.Threading.Tasks;
using TopOptions.Data;
using TopOptions.Infrastructure.Moduls.Users;
using TopOptions.Models.ViewModels.User;
using TopOptions.Models.ViewModels.Users;

namespace TopOptions.Web.Controllers
{
     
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
            var result = await _UserService.UpdateProfile(UserId, dto);
           return RedirectToAction("/Index");
        }
        [HttpPost]
        public async Task<IActionResult> ChangePassword(UserProfileVm dto)
        {
            var result = await _UserService.ChangePassword(UserId, dto);
            return RedirectToAction("Index");
        }
    }
}

