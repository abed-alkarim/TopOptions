using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TopOptions.Models.Entities.Accessories;

namespace TopOptions.Models.ViewModel.Recommendation
{
   public class StrategicRecommendationVm:BaseReturnVm
    {
        public int Id { get; set; }
        public float Price { get; set; }
         public string Notes { get; set; }
         public string Details { get; set; }
        public int SymbolId { get; set; }
        public int TypeId { get; set; }
        public float ProfitRatio { get; set; }
        public float? SellingPrice { get; set; }
        public float? PurchasingPrice { get; set; }


        [DisplayFormat(DataFormatString = "{0:yyyy-MM-dd}", ApplyFormatInEditMode = true)] 
        public DateTime Date { get; set; }

        public TopOptions.Models.Entities.Accessories.Type Type { get; set; }
        public Symbol Symbol { get; set; }

    }
}
