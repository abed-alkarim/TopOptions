using Microsoft.AspNetCore.Http;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TopOptions.Models.DTOs.Plan
{
   public class UpdatePlanDto : CreatePlanDto
    {
        public int Id { get; set; }
        public List<string> StaticFeatures { get; set; }
        public List<PlanFeatrueDto> DynmicFeatures { get; set; }
    }
}
