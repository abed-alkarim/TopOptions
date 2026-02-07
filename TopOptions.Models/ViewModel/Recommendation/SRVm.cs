using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TopOptions.Models.Entities.Accessories;
using TopOptions.Models.Enums;

namespace TopOptions.Models.ViewModel.Recommendation
{
   public class SRVm:BaseReturnVm
    {
        public ProductStatus ProductStatus { get; set; }

        public int Id { get; set; }
        public float Price { get; set; }
        public string Notes { get; set; }
        public string Details { get; set; }
        public int SymbolId { get; set; }
        public int SideId { get; set; }
        public int TypeId { get; set; }
        public decimal ProfitRatio { get; set; }
        public decimal? SellingPrice { get; set; }
        public decimal? PurchasingPrice { get; set; }
        public string ClosedBy { get; set; }
        public DateTime? ClosedAt { get; set; }
        public string Date { get; set; }
        public string SymbolName { get; set; }
        public string SideName { get; set; }
        public string TypeName { get; set; }
        public string RecommendationName { get; set; }
        public TopOptions.Models.Entities.Accessories.Type Type { get; set; }
        public Symbol Symbol { get; set; }
    }
}
