using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TopOptions.Models.Entities.Plan
{
   public class PlanFeatrue:BaseEntity
    {

        [Key]
        public int Id { get; set; }
        public string Name { get; set; }
        public string Key { get; set; }
        public int? Count { get; set; }
        public int PlanId { get; set; }
        [ForeignKey(nameof(PlanId))]
        public Plan Plan { get; set; }
    }
}
