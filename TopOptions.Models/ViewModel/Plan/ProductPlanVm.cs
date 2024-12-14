using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TopOptions.Models.Enums;

namespace TopOptions.Models.ViewModel.Plan
{
   public class ProductPlanVm:BaseReturnVm
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string Period { get; set; }
        public float Price { get; set; }
        public string PlanFeatrues1 { get; set; }
        public string PlanFeatrues2 { get; set; }
        public string PlanFeatrues3 { get; set; }
    }
}
