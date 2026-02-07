using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks; 
using Microsoft.AspNetCore.Authorization;  
using TopOptions.Models.Const;
using TopOptions.Data;
using TopOptions.Models.Enums;
using Microsoft.AspNetCore.Mvc.Filters;

namespace TopOptions.Web.Areas.AdminPortal.Controllers
{
    //[Authorize(Roles = "admin")] 
    [Authorize]
    [Authorize(Policy = "RequireAdminAccess")]

    [Area("AdminPortal")]
    public class BaseController : Controller
    {
        protected readonly ApplicationDbContext _context;
        protected string UserId;
        protected string UserEmail;

        protected UserType UserType;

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
        protected IActionResult DeletedRoleSuccessfully(string message = null, string link = null)
        {
            return Ok(ResponseConst.GetSuccessResponse(string.IsNullOrEmpty(message) ? "تم حذف صلاحيات المستخدم بنجاح" : message, link));
        }
        [NonAction]
        protected IActionResult DeletedPlanSuccessfully(string message = null, string link = null)
        {
            return Ok(ResponseConst.GetSuccessResponse(string.IsNullOrEmpty(message) ? " تم إيقاف خطة المستخدم  " : message, link));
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

        [NonAction]
        protected IActionResult ErrorResponse(string message = null)
        {
            return Ok(ResponseConst.GetErrorResponse(string.IsNullOrEmpty(message) ? "حدث خطأ ما، يرجى المحاولة مرة أخرى" : message));
        }

        [NonAction]
        protected IActionResult ValidationFailedResponse(string message = null)
        {
            var errors = ModelState.Where(x => x.Value.Errors.Count > 0)
                .ToDictionary(
                    kvp => kvp.Key,
                    kvp => kvp.Value.Errors.Select(e => e.ErrorMessage).ToArray()
                );

            return Ok(ResponseConst.GetValidationErrorResponse(string.IsNullOrEmpty(message) ? "يرجى التحقق من المدخلات" : message, errors));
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

                    int TicketOpenNo = _context.Ticket.Where(d => d.TicketStatus == TicketStatus.Open).Count();
                    int ContactNo = _context.Contact.Where(d => d.IsOpend != true).Count();
                    int UserCount = _context.Users.Where(d => !d.IsDelete ).Count();
                    int CoursePlanUsers = _context.PurchaseCoursePlanHistory.Where(d => !d.IsArchive ).Count();
                    int ProductPlanUsers = _context.PurchaseProductPlanHistory.Where(d => !d.IsArchive).Count();


                    var SingleRecCount = _context.SingleRecommendation.Where(d => !d.IsDelete && !d.IsActive && d.CreatedAt == DateTime.Today).Count();
                    var MultiRecCount = _context.SCRecommendations.Where(d => !d.IsDelete && !d.IsActive && d.CreatedAt == DateTime.Today).Count(); 
                    var stockRecordsForToday = _context.Stock.Where(d => !d.IsDelete && !d.IsActive && d.CreatedAt == DateTime.Today).Count();


                    var ClosedSingleRecCount = _context.SingleRecommendation.Where(d => !d.IsDelete && !d.IsActive && d.ProductStatus == ProductStatus.closed && d.CreatedAt == DateTime.Today).Count();
                    var ClosedMultiRecCount = _context.SCRecommendations.Where(d => !d.IsDelete && !d.IsActive && d.ProductStatus == ProductStatus.closed && d.CreatedAt == DateTime.Today).Count();
                    var ClosedstockRecordsForToday = _context.Stock.Where(d => !d.IsDelete && !d.IsActive && d.ProductStatus == ProductStatus.closed && d.CreatedAt == DateTime.Today).Count();




                    float CourseTotalProfit = 0;
                    float ProductTotalProfit = 0;
                     CourseTotalProfit = _context.PurchaseCoursePlanHistory.Sum(d => d.Amount) + CourseTotalProfit;
                     ProductTotalProfit = _context.PurchaseProductPlanHistory.Sum(d => d.Amount) + ProductTotalProfit;




                    var user = _context.Users.FirstOrDefault(x => x.Email == email);
                    UserId = user.Id;
                    UserEmail = email;

                    // Set the last seen time property for the user
                    user.LastSeen = DateTime.UtcNow;
                    user.IsOnline = true;
                    _context.SaveChanges();

                    var permissions = context.HttpContext.Request.Cookies["Permissions"];
                    if (string.IsNullOrEmpty(permissions) && user != null)
                    {
                        var role = _context.Role.FirstOrDefault(x => x.Id == user.RolesId);
                        permissions = role?.Permissions ?? "";
                        context.HttpContext.Response.Cookies.Append("Permissions", permissions);
                    }

                    ViewBag.Permissions = permissions?.Split(",").Where(x => !string.IsNullOrEmpty(x)).ToList() ?? new List<string>();

                    ViewBag.UserEmail = UserEmail;
                    ViewBag.FullName = user?.FullName ?? "";
                    ViewBag.FullNameChar = user?.FullName?.Substring(0, 1) ?? "";
                    ViewBag.UserType = user?.UserType.ToString() ?? "";
                    ViewBag.TicketOpenNo = TicketOpenNo;
                    ViewBag.IsAdmin = true;
                    ViewBag.IsMangement = user.UserType == UserType.Mangement;

                    ViewBag.ContactNo = ContactNo;
                    ViewBag.CourseTotalProfit = CourseTotalProfit;
                    ViewBag.ProductTotalProfit = ProductTotalProfit;
                    ViewBag.stockRecordsForToday = stockRecordsForToday;
                    ViewBag.MultiRecCount = MultiRecCount; 
                    ViewBag.SingleRecCount = SingleRecCount;

                    ViewBag.ClosedStockRecCount = ClosedstockRecordsForToday;
                    ViewBag.ClosedMultiRecCount = ClosedMultiRecCount;
                    ViewBag.ClosedSingleRecCount = ClosedSingleRecCount;


                    ViewBag.ProductPlanUsers = ProductPlanUsers;
                    ViewBag.CoursePlanUsers = CoursePlanUsers;
                    ViewBag.UserCount = UserCount;

                }
                catch (Exception e)
                {
                    Console.WriteLine(e.Message);
                }
            }
        }


    }
}
