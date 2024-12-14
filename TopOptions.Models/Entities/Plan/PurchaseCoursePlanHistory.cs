using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TopOptions.Models.Auth;

namespace TopOptions.Models.Entities.Stores
{
    public class PurchaseCoursePlanHistory : BaseEntity
    {
        public int Id { get; set; }
         public string UserId { get; set; }
         
       

        public int  CoursePlanId { get; set; }
        [ForeignKey(nameof(CoursePlanId))]
        public TopOptions.Models.Entities.Plan.CoursePlan CoursePlan { get; set; }

        //public DateTime? StartDate { get; set; }
        public DateTime? EndDate { get; set; }
        public DateTime? PurchaseDate { get; set; }
        public float Amount { get; set; } 
        public bool IsArchive { get; set; } 
    }
}
