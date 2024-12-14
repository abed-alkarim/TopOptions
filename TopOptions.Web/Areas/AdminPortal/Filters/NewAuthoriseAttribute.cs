using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
using Microsoft.AspNetCore.Routing;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using TopOptions.Data;
using TopOptions.Models.Enums;

namespace TopOptions.Web.Areas.AdminPortal.Filters
{
	public class NewAuthoriseAttribute : ActionFilterAttribute
	{
		public string Permission { get; set; }
		public NewAuthoriseAttribute(string Permission)
		{
			this.Permission = Permission;
		}
		public override void OnActionExecuting(ActionExecutingContext context)
		{
			var _context = (ApplicationDbContext)context.HttpContext.RequestServices.GetService(typeof(ApplicationDbContext));

			var email = context.HttpContext.User.Identity.Name;
			var user = _context.Users.Where(x => x.Email == email)
				.Select(c => new
				{
					Email = c.Email,
					UserType = c.UserType,
					Permissions = c.Roles.Permissions
				}).FirstOrDefault();
			if (user != null)
			{
				var permissions = user.Permissions?.Split(",")
			   .Where(x => !string.IsNullOrEmpty(x)).ToList() ?? new List<string>();

				if (!permissions.Contains(Permission) && user.UserType != UserType.Admin)
				{
					context.Result = new RedirectToRouteResult(
					new RouteValueDictionary
					{
					{ "area","AdminPortal" },
					{ "controller", "HomeBase" },
					{ "action", "AccessDenied" }
					});
				}
			}
			else
			{
				string[] myCookies = context.HttpContext.Request.Cookies.Select(x => x.Key).ToArray();
				foreach (string cookie in myCookies)
				{
					context.HttpContext.Response.Cookies.Delete(cookie);
				}
				context.Result = new RedirectToRouteResult(
					new RouteValueDictionary
					{
					{ "area","AdminPortal" },
					{ "controller", "Account" },
					{ "action", "Login" }
					});
			}

		}
	}
}
