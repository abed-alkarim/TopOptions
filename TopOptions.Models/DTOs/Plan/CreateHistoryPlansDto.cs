using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TopOptions.Models.Enums;

namespace TopOptions.Models.DTOs.Plan
{
   public class CreateHistoryPlansDto
    { 
        public string UserId { get; set; }
        public int PlanId { get; set; }
        public DateTime From { get; set; }
        public DateTime To { get; set; }
        public float Amount { get; set; }
        public PlanPeriod PlanPeriod { get; set; }
        public bool IsArchive { get; set; }
    }
}
