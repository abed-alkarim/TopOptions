using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using TopOptions.Data;
using TopOptions.Models.Auth;
using TopOptions.Models.ViewModel;
using TopOptions.Web.Areas.Identity.Pages.Account;

namespace TopOptions.Web.Areas.AdminPortal.Controllers
{
    [Area("AdminPortal")]

    public class AccountController : Controller
    {
        private readonly ILogger<AccountController> _logger;
        private readonly UserManager<TopOptionsUser> _userManager;
        private readonly SignInManager<TopOptionsUser> _signInManager;
        private readonly ApplicationDbContext _context;

        public AccountController(
              ILogger<AccountController> logger,
              UserManager<TopOptionsUser> userManager,
              SignInManager<TopOptionsUser> signInManager,
              ApplicationDbContext context)
        {
            _logger = logger;
            _userManager = userManager;
            _signInManager = signInManager;
            _context = context;
        }


        public async Task<IActionResult> Login()
        {
             LoginViewModel model = new  LoginViewModel();
            return View(model);
        }



        [HttpPost]
        public async Task<IActionResult> Logout(string returnUrl = null)
        {
            await _signInManager.SignOutAsync();
                return Redirect("/AdminPortal/Account/Login ");
            
        }


        [AllowAnonymous]
        [HttpPost]
    
        public async Task<IActionResult> Login(LoginViewModel model)
        {
 
 
            if (ModelState.IsValid)
            {
                var user = await _userManager.FindByEmailAsync(model.Email);

                if (user == null)
                {
                    ModelState.AddModelError(string.Empty, "   البريد الإلكتروني غير صحيح. ");
                }
                else
                {
                    var result = await _signInManager.PasswordSignInAsync(model.Email, model.Password, true, lockoutOnFailure: false);
                    
                    if (result.Succeeded  && user.IsLocked != true && user.IsFromManagement == true )
                    {
                        if (user.IsActive == true)
                        {
                            var role = _context.Role.FirstOrDefault(x => x.Id == user.RolesId);
                            var rolename = _context.Role.Where(x => x.Id == user.RolesId).Select(s => s.NameEn).FirstOrDefault();

                            HttpContext.Response.Cookies.Append("Permissions", role?.Permissions ?? "");

                            _logger.LogInformation("User logged in.");
                            return LocalRedirect("~/AdminPortal/HomeBase/Index");
                        }
                        else
                        {
                            ModelState.AddModelError(string.Empty, " هذا الحساب مغلق ");
                            return View();
                        }
                    }

                    else if (!await _userManager.CheckPasswordAsync(user, model.Password))
                    {
                        ModelState.AddModelError(string.Empty, " كلمة مرور غير صحيحة. ");
                        return View();
                    }

                 

                   
                }
            }

            return View();
        }
    }

}
