using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text.Encodings.Web;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.UI.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.Extensions.Logging;
using TopOptions.Models.Auth;
using TopOptions.Data;

using Microsoft.AspNetCore.Http;
using TopOptions.Web.Utility;
using Microsoft.AspNetCore.Session;
using System.Security.Claims;
using TopOptions.Models.Entities.Auth;

namespace TopOptions.Web.Areas.Identity.Pages.Account
{
    [AllowAnonymous]
    public class LoginModel : PageModel
    {
        private readonly UserManager<TopOptionsUser> _userManager;
        private readonly SignInManager<TopOptionsUser> _signInManager;
        private readonly ILogger<LoginModel> _logger;
        private readonly ApplicationDbContext _context;
        private readonly ISessionStore _sessionStore;
        
        public LoginModel(SignInManager<TopOptionsUser> signInManager, 
            ILogger<LoginModel> logger,
            UserManager<TopOptionsUser> userManager, ApplicationDbContext  context , ISessionStore  sessionStore)
        {
            _userManager = userManager;
            _signInManager = signInManager;
            _logger = logger;
            _context = context;
            _sessionStore = _sessionStore;
        }

        [BindProperty]
        public InputModel Input { get; set; }

        public IList<AuthenticationScheme> ExternalLogins { get; set; }

        public string ReturnUrl { get; set; }

        [TempData]
        public string ErrorMessage { get; set; }

        public class InputModel
        {
            [Required(ErrorMessage = " * البريد الإلكتروني مطلوب")]
            [EmailAddress]
            public string Email { get; set; }

            [Required(ErrorMessage = " * كلمة المرور مطلوبة")]
            [DataType(DataType.Password)]
            public string Password { get; set; }

            [Display(Name = " تذكرني ؟ ")]
            public bool RememberMe { get; set; }
        }

        public async Task OnGetAsync(string returnUrl = null)
        {
            if (!string.IsNullOrEmpty(ErrorMessage))
            {
                ModelState.AddModelError(string.Empty, ErrorMessage);
            }

            returnUrl ??= Url.Content("~/");

            // Clear the existing external cookie to ensure a clean login process
            await HttpContext.SignOutAsync(IdentityConstants.ExternalScheme);

            ExternalLogins = (await _signInManager.GetExternalAuthenticationSchemesAsync()).ToList();

            ReturnUrl = returnUrl;
        }


        public async Task<IActionResult> OnPostAsync(string returnUrl = null)
        {
            returnUrl ??= Url.Content("~/");

            ExternalLogins = (await _signInManager.GetExternalAuthenticationSchemesAsync()).ToList();

            if (ModelState.IsValid)
            { 
                var result = await _signInManager.PasswordSignInAsync(Input.Email, Input.Password, Input.RememberMe, lockoutOnFailure: true);
                if (result.Succeeded )
                {
                    var user = await _userManager.FindByEmailAsync(Input.Email);

                    _logger.LogInformation("User logged in.");

                    var currentDeviceId = HttpContext.Session.Id;
                    var userIsLoggedInFromAnotherDevice = await IsUserLoggedInFromAnotherDevice(user.Id, currentDeviceId);

                    if (userIsLoggedInFromAnotherDevice)
                    {
                        ModelState.AddModelError(string.Empty, "لقد قمت بتسجيل الدخول بالفعل من جهاز آخر");
                        return Page();
                    }

                    var userDeviceMap = new UserDeviceMap
                    {
                        UserId = user.Id,
                        DeviceId = currentDeviceId,
                        LastLogin = DateTime.Now
                    };
                    _context.UserDeviceMap.Add(userDeviceMap);
                    await _context.SaveChangesAsync();












                    var isAdmin = user.IsFromManagement;
                    var role = _context.Role.FirstOrDefault(x => x.Id == user.RolesId);
                    var rolename = _context.Role.Where(x => x.Id == user.RolesId).Select(s => s.NameEn).FirstOrDefault();
                    HttpContext.Response.Cookies.Append("Permissions", role?.Permissions ?? "");

                    if (isAdmin)
                    {
                        var claims = await _userManager.GetClaimsAsync(user);
                        claims.Add(new Claim("IsFromManagement", "True"));
                        await _userManager.AddClaimsAsync(user, claims);
                    }







                    if (user.IsLocked == true)
                    {
                        ModelState.AddModelError(string.Empty, " هذا الحساب مقفل   ");
                        return Page(); 
                    } 
                    return LocalRedirect(returnUrl);
                }

                if (result.RequiresTwoFactor)
                {
                    return RedirectToPage("./LoginWith2fa", new { ReturnUrl = returnUrl, RememberMe = Input.RememberMe });
                } 
                if (result.IsLockedOut)
                {
                    _logger.LogWarning("User account locked out.");
                    return RedirectToPage("./Lockout");
                }
                else
                {
                    ModelState.AddModelError(string.Empty, "خطأ في البريد الإلكتروني أو كلمة المرور ");
                    return Page();
                }
            }

            // If we got this far, something failed, redisplay form
            return Page();
        }

        private async Task<bool> IsUserLoggedInFromAnotherDevice(string userId, string currentDeviceId)
        {
            var userDeviceMap = _context.UserDeviceMap.FirstOrDefault(x => x.UserId == userId);
            if (userDeviceMap == null) return false;

            if (userDeviceMap.DeviceId != currentDeviceId)
            {
                // User is logged in from another device
                return true;
            }

            return false;
        }
    }
}
