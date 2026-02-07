using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TopOptions.Models.Entities.Accessories;
using TopOptions.Models.Enums;

namespace TopOptions.Models.Entities.NewRecommendations
{
   public class SCRecommendations : BaseEntity
    {
        [Key]
        public int Id { get; set; }
        public int TypeId { get; set; }
        public int? SingleTypeId { get; set; }
        public int SideId { get; set; }
        
        public int SymbolId { get; set; }
        public decimal SellingPrice { get; set; }
        public decimal PurcherPrice { get; set; }
        public decimal ProfitRatio { get; set; }

        public string? Notes { get; set; }
        public DateTime? Date { get; set; }
        public string? Details { get; set; }

        public Symbol Symbol { get; set; }
        public TopOptions.Models.Entities.Accessories.Type Type { get; set; }
        public TopOptions.Models.Entities.SingleRecommendations.SingleType? SingleType { get; set; }
        public TopOptions.Models.Entities.Accessories.Side Side { get; set; }
        public ProductStatus ProductStatus { get; set; }


        public string? ClosedBy { get; set; }
        public DateTime? ClosedAt { get; set; }

        public List<TopOptions.Models.Entities.Accessories.Type> Types { get; set; }
        public List<Symbol> Symbols { get; set; }
    }
}
