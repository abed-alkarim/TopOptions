using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TopOptions.Models.Entities.Analysis;

namespace TopOptions.Models.ViewModel.ClientPortal
{
   public class AnalyticsHomePageVm
    {
        public List<Analysis> AnalysisList { get; set; } 
        public Analysis Analysis { get; set; } 
      
    }
}
