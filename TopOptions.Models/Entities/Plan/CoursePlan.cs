using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TopOptions.Models.Enums;

namespace TopOptions.Models.Entities.Plan
{
   public class CoursePlan:BaseEntity
    {
        [Key]
        public int Id { get; set; } 
        public float Price { get; set; } 
        public string Description { get; set; }
        public string Name { get; set; }
        public int Duration { get; set; }
        //public PlanPeriod Period { get; set; } = PlanPeriod.Yearly;



    }
}
