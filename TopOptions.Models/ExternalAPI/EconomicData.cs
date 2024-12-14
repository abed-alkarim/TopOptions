using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TopOptions.Models.ExternalAPI
{
   public class EconomicData
    {
        public string Country { get; set; }
        public string Category { get; set; }
        public string Event { get; set; }
        public DateTime Date { get; set; }
        public string Reference { get; set; }
        public string Unit { get; set; }
        public double Actual { get; set; }
        public double Previous { get; set; }
        public double Forecast { get; set; }
    }
}
