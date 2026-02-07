using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TopOptions.Models.Entities.Accessories;
using TopOptions.Models.Enums;

namespace TopOptions.Models.Entities.SingleRecommendations
{
    public class SingleRecommendation : BaseEntity
    {
        [Key]
        public int Id { get; set; }

        public int SymbolId { get; set; }  
        public int SingleTypeId { get; set; }  
        public int Strike { get; set; } 
        public DateTime? Date { get; set; } 
        public decimal Price { get; set; }  
        public string? Notes { get; set; } 
        public string? TypeContent { get; set; }

        public Symbol Symbol { get; set; }
        public SingleType SingleType  { get; set; }

        public ProductStatus ProductStatus { get; set; }
        public string? ClosedBy { get; set; }
        public DateTime? ClosedAt { get; set; }

        public List<SingleType> SingleTypes { get; set; } 
        public List<Symbol> Symbols { get; set; }

        public decimal ProfitRatio { get; set; }
        public decimal PurcherPrice { get; set; }
    }
}
