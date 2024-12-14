using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.UI.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.WebUtilities;
using TopOptions.Models.Auth;

namespace TopOptions.Web.Areas.Identity.Pages.Account
{
    [AllowAnonymous]
    public class ConfirmEmailModel : PageModel
    {
        private readonly UserManager<TopOptionsUser> _userManager;
        private readonly IEmailSender _EmailSender; 
        public ConfirmEmailModel(UserManager<TopOptionsUser> userManager, IEmailSender EmailSender)
        {
            _userManager = userManager;
            _EmailSender = EmailSender;
        }

        [TempData]
        public string StatusMessage { get; set; }

        public async Task<IActionResult> OnGetAsync(string userId, string code)
        {
            if (userId == null || code == null)
            {
                return RedirectToAction("Index", "Home");
            }

            var user = await _userManager.FindByIdAsync(userId);
            if (user == null)
            {
                throw new ApplicationException($"Unable to load user with ID '{userId}'.");
            }

            var result = await _userManager.ConfirmEmailAsync(user, code);
            if (result.Succeeded)
            {
                StatusMessage = "شكرا لك على تأكيد بريدك الإلكتروني.";
                return Page();
            }
            else
            {
                code = await _userManager.GenerateEmailConfirmationTokenAsync(user);
                var callbackUrl = Url.Action("ConfirmEmail", "Account", new { userId = user.Id, code = code }, protocol: HttpContext.Request.Scheme);
                await _EmailSender.SendEmailAsync(user.Email, "Confirm your email",
                    $"We detected an invalid confirmation code for your account. Please confirm your account by clicking this link: <a href='{callbackUrl}'>link</a>.");

                return RedirectToAction("Index", "Home");
            }
        }
    }
}
