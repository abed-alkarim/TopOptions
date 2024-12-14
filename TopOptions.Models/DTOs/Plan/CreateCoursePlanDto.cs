using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TopOptions.Models.DTOs.Plan
{
   public  class CreateCoursePlanDto 
    {
        public string Name { get; set; }
        public float Price { get; set; }
        public int Duration { get; set; }
        

    }
}
