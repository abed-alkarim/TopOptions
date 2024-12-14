using Microsoft.AspNetCore.Mvc.Rendering;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TopOptions.Models.Entities.Accessories;

namespace TopOptions.Models.DTOs.Stock
{
   public class CreateStockDto
    {
        public Symbol Symbol { get; set; }
        public int SymbolId { get; set; }


        [Required]
        public string Content { get; set; }

        [Required]
        public decimal SellingPrice { get; set; }
        public decimal PurcherPrice { get; set; }
        public decimal ProfitRatio { get; set; }


        public List<SelectListItem> SymbolDrop { get; set; }
    }
}
