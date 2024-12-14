using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TopOptions.Models.ViewModels.Plan
{
    public class CurrentPlanVm
    {
		public string Name { get; set; }
		public int DayesLeft { get; set; }
		public string DayLeft { get; set; }
		public string Notes { get; set; }
        public float Amount { get; set; }


        public string PlanName { get; set; }
        public string PlanPeriod { get; set; }
        public float PlanPrice { get; set; }
        public string PlanDescription { get; set; }
        
    }
}
