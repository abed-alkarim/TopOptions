using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TopOptions.Models.Entities.Accessories;
using TopOptions.Models.Enums;

namespace TopOptions.Models.Entities.Stock
{
   public class Stock:BaseEntity
    {
        [Key]
        public int Id { get; set; }
        public Symbol Symbol { get; set; }
        public int SymbolId { get; set; } 
        public string Content { get; set; }

        public decimal SellingPrice { get; set; }
        public decimal PurcherPrice { get; set; }
        public decimal ProfitRatio { get; set; }
        public string? ClosedBy { get; set; }
        public DateTime? ClosedAt { get; set; }
        public ProductStatus ProductStatus { get; set; }

         public List<Symbol> Symbols { get; set; }
    }
}
