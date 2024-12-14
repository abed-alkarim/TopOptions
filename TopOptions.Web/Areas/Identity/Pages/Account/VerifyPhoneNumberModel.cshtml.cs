using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.Extensions.Logging;
using TopOptions.Models.Auth;
using TopOptions.Web.Utility;

namespace TopOptions.Web.Areas.Identity.Pages.Account
{
    public class VerifyPhoneNumberModel : PageModel
    {
        private readonly ISmsSender _smsService;
        private readonly UserManager<TopOptionsUser> _userManager;
        private readonly ILogger<VerifyPhoneNumberModel> _logger;


        public VerifyPhoneNumberModel(ISmsSender smsService, ILogger<VerifyPhoneNumberModel> logger, UserManager<TopOptionsUser> userManager)
        {
            _smsService = smsService;
            _userManager = userManager;
            _logger = logger;
        }

        [BindProperty]
        public string PhoneNumber { get; set; }

        [BindProperty]
        public string VerificationCode { get; set; }

        public int TimerDurationInSeconds => 60;

       

        public async Task<IActionResult> OnPostAsync()
        {
            if (ModelState.IsValid)
            {
                // Retrieve the verification code and phone number from TempData
                var verificationCode = TempData["VerificationCode"] as string;
                var phoneNumber = TempData["PhoneNumber"] as string;

                if (VerificationCode == verificationCode)
                {
                    // Code is correct, so update user's phone number
                    var user = await _userManager.GetUserAsync(User);
                    user.PhoneNumber = phoneNumber;

                    var result = await _userManager.UpdateAsync(user);
                    if (result.Succeeded)
                    {
                        _logger.LogInformation("User phone number updated.");
                        return RedirectToPage("/Index");
                    }
                    else
                    {
                        foreach (var error in result.Errors)
                        {
                            ModelState.AddModelError(string.Empty, error.Description);
                        }
                    }
                }
                else
                {
                    ModelState.AddModelError(string.Empty, "Invalid verification code.");
                }
            }

            return Page();
        }

    }
}
