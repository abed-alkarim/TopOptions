using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TopOptions.Models.Enums;

namespace TopOptions.Models.DTOs.Plan
{
   public class CreateProductPlanDto
    { 
        public string Name { get; set; }
        public PlanPeriod Period { get; set; }
        public float Price { get; set; }
        public string PlanFeatrues1 { get; set; }
        public string PlanFeatrues2 { get; set; }
        public string PlanFeatrues3 { get; set; }
    }
}
