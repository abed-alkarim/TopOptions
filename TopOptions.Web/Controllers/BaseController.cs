

using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Claims;
using TopOptions.Data;
using TopOptions.Models.Const;
using TopOptions.Models.Enums;

namespace TopOptions.Web.Controllers
{
    //[Authorize]
    //[AuthFilter] 
    public class BaseController : Controller
	{
		protected readonly ApplicationDbContext _context;
		protected string UserId;
		protected UserType UserType;
		protected ItemType ItemType;
		protected string UserEmail;
		protected string UserName;
        
        public BaseController(ApplicationDbContext context)
		{
			_context = context;
		}

		protected IActionResult CreatedSuccessfully(string message = null, string link = null)
		{
			return Ok(ResponseConst.GetSuccessResponse(string.IsNullOrEmpty(message) ? "تم إنشاء العنصر بنجاح" : message, link));
		}
		[NonAction]
		protected IActionResult UpdatedSuccessfully(string message = null, string link = null)
		{
			return Ok(ResponseConst.GetSuccessResponse(string.IsNullOrEmpty(message) ? "تم تحديث العنصر بنجاح" : message, link));
		}
		[NonAction]
		protected IActionResult DeletedSuccessfully(string message = null, string link = null)
		{
			return Ok(ResponseConst.GetSuccessResponse(string.IsNullOrEmpty(message) ? "تم حذف العنصر بنجاح" : message, link));
		}
		[NonAction]
		protected IActionResult ActivatedSuccessfully(bool isActive, string message = null, string link = null)
		{
			return Ok(ResponseConst.GetSuccessResponse(string.IsNullOrEmpty(message)
				? isActive
				? "تم   تنشيط العنصر بنجاح"
				: "تم إلغاء تنشيط العنصر بنجاح"
				: message, link));
		}
        protected UserType GetUserType()
        {
            return UserType;
        }
        public override void OnActionExecuting(ActionExecutingContext context)
        {
            if (User.Identity.IsAuthenticated)
            {
                base.OnActionExecuting(context);
                try
                {
                    var email = context.HttpContext.User.Identity.Name;

                    var user = _context.Users.FirstOrDefault(x => x.Email == email);
                    UserId = user.Id;
                    UserEmail = email;

                    // Set the last seen time property for the user
                    user.LastSeen = DateTime.UtcNow;
                    user.IsOnline = true;
                    _context.SaveChanges();


                    UserId = user.Id;
                    UserEmail = user.Email;
                    UserName = user.FullName;
                    ViewBag.UserId = UserId;
                    ViewBag.UserEmail = email;
                    ViewBag.FullName = user?.FullName ?? "";
                    ViewBag.FullNameChar = user?.FullName?.Substring(0, 3) ?? "";
                    var IsInProductPlan = _context.PurchaseProductPlanHistory.Any(d => d.ProductPlanId != 0 && d.UserId == UserId && !d.IsArchive);
                    var GetCoursePlan = _context.PurchaseCoursePlanHistory.Any(d => d.CoursePlanId != 0 && d.UserId == UserId && !d.IsArchive);
                    ViewBag.IsUserInProductPlan = IsInProductPlan;
                    ViewBag.IsUserInCoursePlan = GetCoursePlan;
                    ViewBag.UserType = user?.UserType.ToString() ?? "";
                    bool IsAnyMessageRecived = false;
                    var userTicket = _context.Ticket.Where(d => d.ClientName == UserEmail && d.TicketStatus == TicketStatus.Open).ToList();
                    if (userTicket != null)
                    {
                        foreach (var item in userTicket)
                        {
                            IsAnyMessageRecived =  _context.Message.Any(d => d.IsReplay == true && d.TicketId == item.Id && d.MassegeType  == MassegeType.UnReaded);
                        }
                    } 
                    ViewBag.IsAnyMessageRecived = IsAnyMessageRecived;


                }
                catch (Exception e)
                {
                    Console.WriteLine(e.Message);
                }
            }
        }
     
    }
}
