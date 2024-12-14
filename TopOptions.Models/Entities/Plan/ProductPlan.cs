using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TopOptions.Models.Enums;

namespace TopOptions.Models.Entities.Plan
{
   public class ProductPlan:BaseEntity
    {
        [Key]
        public int Id { get; set; }
        public string Name { get; set; }
        public PlanPeriod Period { get; set; }
        public float Price { get; set; }
        public string PlanFeatrues1 { get; set; }
        public string PlanFeatrues2 { get; set; }
        public string PlanFeatrues3 { get; set; }

    }
}
