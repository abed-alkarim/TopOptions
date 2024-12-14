using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TopOptions.Models.ViewModel.Recommendation
{
  public class MultiRecommendationVm:BaseReturnVm
    { 
        public int Id { get; set; }
        public float Price { get; set; }

        [DisplayFormat(DataFormatString = "{0:yyyy-MM-dd}", ApplyFormatInEditMode = true)]
        public DateTime Date { get; set; }
        public string Notes { get; set; }
        public int SymbolId { get; set; }
        public int TypeId { get; set; }
        public float ProfitRatio { get; set; }
        public float? SellingPrice { get; set; }
        public float? PurchasingPrice { get; set; }
        public string Type { get; set; }

        public List<OrderDetailsVm> OrderDetailsVm { get; set; }
        public string SymbolName { get; set; }
        public string TypeName { get; set; }
    }
}
 