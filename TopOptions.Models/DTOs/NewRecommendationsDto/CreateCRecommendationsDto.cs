using Microsoft.AspNetCore.Mvc.Rendering;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TopOptions.Models.Entities.Accessories;

namespace TopOptions.Models.DTOs.NewRecommendationsDto
{
  public  class CreateCRecommendationsDto
    {
        [Required]
        public int TypeId { get; set; }

        [Required]
        public int SymbolId { get; set; }

        [Required]
        public int SideId { get; set; }

        public DateTime Date { get; set; }

        [Required]
        public decimal SellingPrice { get; set; }
        public decimal PurcherPrice { get; set; }
        public decimal ProfitRatio { get; set; }
        
        public string SymbolName { get; set; }
        public string TypeName { get; set; }
        public string Notes { get; set; }

        [Required]
        public string Details { get; set; }

        public List<SelectListItem> SymbolDrop { get; set; }
        public List<SelectListItem> TypeDrop { get; set; }
        public List<SelectListItem> SideDrop { get; set; }



        public Symbol Symbol { get; set; }
        public TopOptions.Models.Entities.Accessories.Side Side { get; set; }
        public TopOptions.Models.Entities.Accessories.Type Type { get; set; }

    }
}
