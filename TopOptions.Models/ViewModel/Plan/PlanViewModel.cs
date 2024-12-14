using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TopOptions.Models.DTOs.Plan;

namespace TopOptions.Models.ViewModel.Plan
{
    public class PlanViewModel
    {
        public PlanDto Plan { get; set; }
        public List<PlanFeatrueDto> PlanFeatures { get; set; }

    }
}
