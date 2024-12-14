using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TopOptions.Models.ViewModels.PricingPlans
{
   public class PricingPlansVM
    {

        public int Id { get; set; }
        public DateTime created_at { get; set; }
        public DateTime updated_at { get; set; }
        public string name { get; set; }
        public double price { get; set; }
        public string currency { get; set; }
        public int course_id { get; set; }
        public int free_trial_length { get; set; } 

    }
}
