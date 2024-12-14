using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Claims;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using TopOptions.Data;
using TopOptions.Models.Auth;

namespace TopOptions.Web.Areas.Identity.Pages.Account
{
    [AllowAnonymous]
    public class LogoutModel : PageModel
    {
        private readonly SignInManager<TopOptionsUser> _signInManager;
        private readonly ILogger<LogoutModel> _logger;
        private readonly ApplicationDbContext _context;

        public LogoutModel(SignInManager<TopOptionsUser> signInManager, ApplicationDbContext context ,ILogger<LogoutModel> logger)
        {
            _signInManager = signInManager;
            _context = context;
            _logger = logger;
        }

        public void OnGet()
        {
        }

        public async Task<IActionResult> OnPost(string returnUrl = null)
        {
            
            var userId = HttpContext.User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            var deviceId = HttpContext.Session.Id;

            // Remove the record from UserDeviceMap table
            var userDeviceMap = await _context.UserDeviceMap.FirstOrDefaultAsync(x => x.UserId == userId && x.DeviceId == deviceId);
            if (userDeviceMap != null)
            {
                _context.UserDeviceMap.Remove(userDeviceMap);
                await _context.SaveChangesAsync();
            }


            await _signInManager.SignOutAsync();
            _logger.LogInformation("User logged out.");
            if (returnUrl != null)
            {
                return LocalRedirect(returnUrl);
            }
            else
            {
                return RedirectToPage();
            }
        }
    }
}
