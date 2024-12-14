using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TopOptions.Infrastructure.Moduls.HttpRequests;
using TopOptions.Models.ViewModels.Plan;

namespace TopOptions.Infrastructure.Moduls.Payment
{
    public interface IPaymentService
    {
        Task<string> PurchaseCoursePlan(int planId, string userId, string url);
        Task<string> PurchaseProductPlan(int planId, string userId, string url);
        Task<string> RenewalProductPlan(int planId, string userId, string url);

        Task CheckProductPayment(ResponseChargeApi dto);
        Task CheckCoursePayment(ResponseChargeApi dto);
        Task<CurrentPlanVm> GetCurrentPlan(string? UserId);
        Task<CurrentPlanVm> GetCoursePlan(string? UserId);


        
    }
}
