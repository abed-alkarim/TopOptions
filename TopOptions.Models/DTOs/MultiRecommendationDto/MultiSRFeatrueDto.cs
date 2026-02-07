using Microsoft.AspNetCore.Mvc.Rendering;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TopOptions.Models.ViewModel;

namespace TopOptions.Models.DTOs.MultiRecommendationDto
{
    public class MultiSRFeatrueDto : BaseReturnVm
    {
        public StrategicRecommendationDto StrategicRecommendationDto { get; set; }
        public List<OrderDetailsDto> OrderDetailsDto { get; set; }
        public List<SelectListItem>? SideDrop { get; set; }
        public List<SelectListItem>? StrikeDrop { get; set; }
        public List<SelectListItem>? SymbolDrop { get; set; }
        public List<SelectListItem>? TypeDrop { get; set; }
    }
}
