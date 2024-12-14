using Microsoft.AspNetCore.Http;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TopOptions.Models.Enums;

namespace TopOptions.Models.DTOs.Plan
{
   public class CreatePlanDto
    {
        [Required]
        public string NameAr { get; set; }
 
        public IFormFile Logo { get; set; }
        public PlanPeriod Period { get; set; }
        [Required]
        public float Price { get; set; }
        public string Featrues { get; set; }
        public string[] key { get; set; }
        public int[] count { get; set; }
    }
}
