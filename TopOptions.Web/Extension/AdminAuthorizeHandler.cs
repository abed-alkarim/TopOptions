using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Claims;
using System.Text.Encodings.Web;
using System.Threading.Tasks;
using TopOptions.Models.Auth;

namespace TopOptions.Web.Extension
{
    public class AdminAuthorizeHandler : AuthenticationHandler<AuthenticationSchemeOptions>
    {
        private readonly UserManager<TopOptionsUser> _userManager;

        public AdminAuthorizeHandler(UserManager<TopOptionsUser>  userManager,IOptionsMonitor<AuthenticationSchemeOptions> options, ILoggerFactory logger, UrlEncoder encoder, ISystemClock clock)
            : base(options, logger, encoder, clock)
        {
            _userManager =  userManager;
        }

        protected override async Task<AuthenticateResult> HandleAuthenticateAsync()
        {
            var authResult = await Context.AuthenticateAsync(CookieAuthenticationDefaults.AuthenticationScheme);
            if (!authResult.Succeeded)
            {
                return AuthenticateResult.Fail("Cookie authentication failed");
            }

            // Check if the user is in a specific group
            var user = await _userManager.GetUserAsync(authResult.Principal);
            if (user != null)
            {
                var identity = new ClaimsIdentity("AdminAuthorize");
                identity.AddClaim(new Claim(ClaimTypes.Name, authResult.Principal.Identity.Name));
                var principal = new ClaimsPrincipal(identity);
                var ticket = new AuthenticationTicket(principal, "AdminAuthorize");
                return AuthenticateResult.Success(ticket);
            }

            // User is not authorized
            return AuthenticateResult.Fail("User is not authorized");
        }
    }
    }
