using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using TopOptions.Data;
using TopOptions.Infrastructure.Moduls.Analytics;
using TopOptions.Infrastructure.Moduls.Payment;
using TopOptions.Models.ViewModel.ClientPortal;

namespace TopOptions.Web.Controllers
{
    [Authorize] 
    public class PlanController : BaseController
    {
        private readonly IPaymentService _paymentService;
        public PlanController(ApplicationDbContext context, IPaymentService ITapPaymentService) : base(context)
        {
            _paymentService = ITapPaymentService;
        }

        public async Task<IActionResult> Index()
        {
            return View(); 
        }

        public async Task<IActionResult> GetCurrentPlan(string? UserId)
        { 
            return Json(await _paymentService.GetCurrentPlan(UserId));
        }

        public async Task<IActionResult> GetCoursePlan(string? UserId)
        {
            return Json(await _paymentService.GetCoursePlan(UserId));
        }

    }
}
