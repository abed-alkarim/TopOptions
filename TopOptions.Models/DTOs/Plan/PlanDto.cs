using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TopOptions.Models.Enums;

namespace TopOptions.Models.DTOs.Plan
{
   public class PlanDto
    {
        public int Id { get; set; }
        [Required]
        public string Name { get; set; }

        [Required]
        public float Price { get; set; }
        public PlanPeriod Period { get; set; }
        public List<string> Features { get; set; }

        public bool IsActive { get; set; } 
        public bool IsDelete { get; set; }

        public List<PlanFeatrueDto> PlanFeatures { get; set; }

    }
}
