using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TopOptions.Models.ViewModel.Recommendation
{
  public  class OrderDetailsVm:BaseReturnVm
    {
        public int Id { get; set; }

        public float? SPrice { get; set; }
        public DateTime? SDate { get; set; }
        public string SNotes { get; set; }


        public int? SStrikId { get; set; }
        public int? SSideId { get; set; }

        public float? SProfitRatio { get; set; }
        public float? SSellingPrice { get; set; }
        public float? SPurchasingPrice { get; set; }


        public int StrategicRecommendationsId { get; set; }
    }
}
