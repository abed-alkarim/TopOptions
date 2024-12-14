using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TopOptions.Models.ViewModel.Plan
{
  public  class PurchaseCoursePlanHistoriesVm
    {
        public int Id { get; set; }
        public string UserId { get; set; } 
        public string UserName { get; set; }
        public int CoursePlanId { get; set; } 
        public string  PlanName { get; set; }
        public string PurchaseDate { get; set; }
        public float Amount { get; set; } 
        public bool IsArchive { get; set; }

        public string EndDate { get; set; }

        public bool IsSubscribe { get; set; }

        public string DayesLeft { get; set; }
    }


    public class PurchaseProductPlanHistoryVm
    {
        public int Id { get; set; }
        public string UserId { get; set; }
        public string UserName { get; set; }
         public int ProductPlanId { get; set; }
        public string PlanName { get; set; }
        public string StartDate { get; set; }
        public string EndDate { get; set; }
        public string DayesLeft { get; set; }
        public string PurchaseDate { get; set; }
        public float Amount { get; set; }
        public bool IsArchive { get; set; }
        public bool IsSubscribe { get; set; }

    }
}
