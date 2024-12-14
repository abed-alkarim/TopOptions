using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TopOptions.Models.DTOs.Plan
{
   public class FeatureDto
    {
        public string Key { get; set; }
        [Required]
        public string Name { get; set; }
    }
    public class AllFeatureDto
    {
        public List<FeatureDto> StaticFeatures { get; set; }
        public List<FeatureDto> DynamicFeatures { get; set; }
    }

}
