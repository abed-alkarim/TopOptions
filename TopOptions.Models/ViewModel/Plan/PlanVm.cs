using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TopOptions.Models.Entities.Plan;
using TopOptions.Models.Enums;
using TopOptions.Models.ViewModel.Plan;

namespace TopOptions.Models.ViewModels.Plan
{
   public class PlanVm
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string LogoPath { get; set; }
        public PlanPeriod Period { get; set; }
        public string Price { get; set; }
        public string CreatedAt { get; set; }
		public bool IsActive { get; set; }
        public List<PlanFeatrue> PlanFeatures { get; set; }

    }
}
