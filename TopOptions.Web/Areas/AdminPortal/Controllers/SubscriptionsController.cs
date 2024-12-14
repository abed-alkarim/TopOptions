using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using TopOptions.Data;
using TopOptions.Infrastructure.Moduls.TapPayments;
using TopOptions.Models.Const;
using TopOptions.Models.DTOs.Helpers;
using TopOptions.Web.Areas.AdminPortal.Filters;

namespace TopOptions.Web.Areas.AdminPortal.Controllers
{
    [Area("AdminPortal")]
    public class SubscriptionsController : BaseController
    {
        private readonly ITapPaymentService _tapPaymentService;
        public SubscriptionsController(ApplicationDbContext context, ITapPaymentService  tapPaymentService) : base(context)
        {
            _tapPaymentService = tapPaymentService;
        }

        [HttpPost]
        public async Task<JsonResult> GetAll(Pagination pagination, Query query)
        {
            var response = await _tapPaymentService.GetAll(pagination, query, false);
            return Json(response);
        }
        [HttpPost]
        public async Task<JsonResult> Archived(Pagination pagination, Query query)
        {
            var response = await _tapPaymentService.CoursesArchived(pagination, query);
            return Json(response);
        }

        [NewAuthorise(AppPermission.Role)]
        public IActionResult Archived()
        {
            return View();
        }


        [NewAuthorise(AppPermission.Role)]
        public IActionResult Index()
        {
            return View();
        }

    }
}
