using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks; 
using TopOptions.Models.Enums;

namespace TopOptions.Models.Entities.Plan
{
    public class Plan:BaseEntity
    {
        [Key]
        public int Id { get; set; }
        public string Name { get; set; }  
        public PlanPeriod Period { get; set; }
        public float Price { get; set; }

        public List<PlanFeatrue> PlanFeatrues { get; set; }
    }
}
