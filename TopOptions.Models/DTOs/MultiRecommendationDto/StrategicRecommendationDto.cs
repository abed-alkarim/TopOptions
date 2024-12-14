using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TopOptions.Models.Entities.Accessories;

namespace TopOptions.Models.DTOs.MultiRecommendationDto
{
   public class StrategicRecommendationDto
    {
        public int Id { get; set; }
        public float Price { get; set; }
        public DateTime Date { get; set; }
        public string Notes { get; set; }
        public int SymbolId { get; set; }
        public int TypeId { get; set; }
        public float ProfitRatio { get; set; }
        public float? SellingPrice { get; set; }
        public float? PurchasingPrice { get; set; }
        public string Type { get; set; }
        public bool IsActive { get; set; }
        public bool IsDelete { get; set; }

        public Symbol Symbol { get; set; }
        public Entities.Accessories.Type Types { get; set; }
        
        public List<OrderDetailsDto> OrderDetailsDto { get; set; }
    }
}
