using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TopOptions.Models.Enums;

namespace TopOptions.Models.ViewModel.Recommendation
{
   public class SingleRecommendationVm : BaseReturnVm
    {
        public int Id { get; set; } 
        public int SymbolId { get; set; } 
        public int SingleTypeId { get; set; } 
        public int Strike  { get; set; }

 
        public string Date { get; set; } 
        public decimal Price { get; set; } 
        public string Notes { get; set; }
        public string TypeContent { get; set; }
        public string Symbol { get; set; } 
        public string Type { get; set; }
        public string ClosedBy { get; set; }
        public string ClosedAt { get; set; }
        public decimal ProfitRatio { get; set; }
        public decimal PurcherPrice { get; set; }
        public ProductStatus ProductStatus { get; set; }
    }
}
