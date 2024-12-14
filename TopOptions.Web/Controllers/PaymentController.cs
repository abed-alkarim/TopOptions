using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using TopOptions.Data;
using TopOptions.Infrastructure.Moduls.Analytics;
using TopOptions.Infrastructure.Moduls.HttpRequests;
using TopOptions.Infrastructure.Moduls.Payment;
using TopOptions.Infrastructure.Moduls.TapPayments;
using TopOptions.Models.ViewModel.ClientPortal;

namespace TopOptions.Web.Controllers
{
    [Authorize] 
    public class PaymentController : BaseController
    {
        private readonly IPaymentService _paymentService;
        public PaymentController(ApplicationDbContext context, IPaymentService ITapPaymentService) : base(context)
        {
            _paymentService = ITapPaymentService; 
        }


       



        public async Task<IActionResult> PurchaseProductPlan(int id)
        {
            return Json(await _paymentService.PurchaseProductPlan(id,  UserId,  $"{Request.Scheme}://{Request.Host.Value}{Request.PathBase.Value}"));
        }
        public async Task<IActionResult> PurchaseCoursePlan(int id)
        {
            return Json(await _paymentService.PurchaseCoursePlan(id, UserId, $"{Request.Scheme}://{Request.Host.Value}{Request.PathBase.Value}"));
        }

        [AllowAnonymous]
        public async Task<IActionResult> CheckCoursePayment([FromBody] ResponseChargeApi dto)
        {
            await _paymentService.CheckCoursePayment(dto);
            return Json(new { });
        }
        [AllowAnonymous]
        public async Task<IActionResult> CheckProductPayment([FromBody] ResponseChargeApi dto)
        {
            await _paymentService.CheckProductPayment(dto);
            return Json(new { });
        }


    }
}
