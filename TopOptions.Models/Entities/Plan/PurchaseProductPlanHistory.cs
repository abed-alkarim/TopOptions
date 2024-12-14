using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TopOptions.Models.Auth;

namespace TopOptions.Models.Entities.Stores
{
    public class PurchaseProductPlanHistory : BaseEntity
    {
       
        public int Id { get; set; } 

        public string UserId { get; set; }
      
        public int ProductPlanId { get; set; }
        [ForeignKey(nameof(ProductPlanId))]
        public TopOptions.Models.Entities.Plan.ProductPlan ProductPlan { get; set; } 
        public DateTime? StartDate { get; set; }
        public DateTime?  EndDate { get; set; }  
        public DateTime? PurchaseDate { get; set; }
        public float Amount { get; set; } 
        public bool IsArchive { get; set; } 
    }
}
