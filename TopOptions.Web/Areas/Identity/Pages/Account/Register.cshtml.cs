using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Text.Encodings.Web;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.UI.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.WebUtilities;
using Microsoft.Extensions.Logging;
using TopOptions.Models.Auth;
using TopOptions.Web.Utility;

namespace TopOptions.Web.Areas.Identity.Pages.Account
{
    [AllowAnonymous]
    public class RegisterModel : PageModel
    {
        private readonly SignInManager<TopOptionsUser> _signInManager;
        private readonly UserManager<TopOptionsUser> _userManager;
        private readonly ILogger<RegisterModel> _logger;
        private readonly IEmailSender _emailSender;
        private readonly ISmsSender _smsSender;

        public RegisterModel(
            UserManager<TopOptionsUser> userManager,
            SignInManager<TopOptionsUser> signInManager,
            ILogger<RegisterModel> logger,
            IEmailSender emailSender,
             ISmsSender  smsSender)
        {
            _userManager = userManager;
            _userManager = userManager;
            _signInManager = signInManager;
            _logger = logger;
            _smsSender = smsSender;
        }

        [BindProperty]
        public InputModel Input { get; set; }

        public string ReturnUrl { get; set; }

        public IList<AuthenticationScheme> ExternalLogins { get; set; }

        public class InputModel
        {
            [Required(ErrorMessage = " هذا الحقل مطلوب")]
            [EmailAddress(ErrorMessage = " ليس عنوان بريد إلكتروني صالحًا")]
            [Display(Name = " * البريد الإلكتروني مطلوب ")]
            [Remote(action: "IsUserNameAvailable", controller: "Account", ErrorMessage = "اسم المستخدم '{0}' مستخدم بالفعل.")]

            public string Email { get; set; }




            [Required(ErrorMessage = " هذا الحقل مطلوب")]
            public bool AgreetTermsPrivacy { get; set; }

            [Required(ErrorMessage = " هذا الحقل مطلوب")]
            [Display(Name = " * الإسم الثلاثي مطلوب ")]
            public string FullName { get; set; }

            [Required(ErrorMessage = " هذا الحقل مطلوب")]
            [Display(Name = " * رقم الهاتف  مطلوب ")]
            public string PhoneNumber { get; set; }


            [Required(ErrorMessage = " هذا الحقل مطلوب")]
            [StringLength(100, ErrorMessage = " الحد الأدنى لكلمة المرور 6 حروف", MinimumLength = 6)]
            [DataType(DataType.Password)]
            [Display(Name = " كلمة المرور مطلوبة * ")]
            public string Password { get; set; }


            [Required(ErrorMessage = " هذا الحقل مطلوب")] 
            [DataType(DataType.Password)]
            [Display(Name = "  تأكيد كلمة المرور")]
            [Compare("Password", ErrorMessage = " كلمة المرور وتأكيد كلمة المرور غير متطابقتين .")]
            public string ConfirmPassword { get; set; }
        }

        public async Task OnGetAsync(string returnUrl = null)
        {
            ReturnUrl = returnUrl;
            ExternalLogins = (await _signInManager.GetExternalAuthenticationSchemesAsync()).ToList();
        }

        public async Task<IActionResult> OnPostAsync(string returnUrl = null)
        {
            returnUrl ??= Url.Content("~/");
            ExternalLogins = (await _signInManager.GetExternalAuthenticationSchemesAsync()).ToList();
            if (ModelState.IsValid)
            {
                var user = new TopOptionsUser { UserName = Input.Email, Email = Input.Email , UserPassword = Input.Password, EmailConfirmed = true ,IsActive =true , IsDelete=false, FullName = Input.FullName , PhoneNumber = Input.PhoneNumber, IsFromManagement=false};
                var result = await _userManager.CreateAsync(user, Input.Password);

               

                if (result.Succeeded)
                {
                    _logger.LogInformation("User created a new account with password.");


                    //// Send verification code 
                    //await SendVerificationCode(Input.PhoneNumber); 
                    //return RedirectToPage("VerifyPhoneNumber", new { returnUrl });


                    //var code = await _userManager.GenerateEmailConfirmationTokenAsync(user);
                    //var callbackUrl = Url.Action("ConfirmEmail", "Account", new { userId = user.Id, code = code }, protocol: HttpContext.Request.Scheme);
                    //await _emailSender.SendEmailAsync(Input.Email, "Confirm your email",
                    //    $"Please confirm your account by clicking this link: <a href='{callbackUrl}'>link</a>");


                    await _signInManager.SignInAsync(user, isPersistent: false);
                    return RedirectToAction("Index", "Home");

                }
                foreach (var error in result.Errors)
                {
                    ModelState.AddModelError(string.Empty, error.Description);
                }
            }

            return Page();
        }


        private async Task SendVerificationCode(string phoneNumber)
        {
            var code = new Random().Next(100000, 999999).ToString();
            var message = $"Your verification code is {code}";

            await _smsSender.SendSmsAsync(phoneNumber, message);

            // Store the verification code in TempData for later validation
            TempData["VerificationCode"] = code;
            TempData["PhoneNumber"] = phoneNumber;
        }


    }
}

//if (_userManager.Options.SignIn.RequireConfirmedAccount)
//{
//    return RedirectToPage("RegisterConfirmation", new { email = Input.Email, returnUrl = returnUrl });
//}
//else
//{
//    await _signInManager.SignInAsync(user, isPersistent: true);
//    return LocalRedirect(returnUrl);
//}