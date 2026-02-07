using Microsoft.AspNetCore.Mvc.Rendering;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TopOptions.Models.Entities.Accessories;
using TopOptions.Models.Entities.SingleRecommendations;

namespace TopOptions.Models.DTOs.SingleRecommendation
{
   public class CreateSingleRecommendationDto
    {
          

        [Required(ErrorMessage = "يرجى اختيار الرمز")]
        public int? SymbolId { get; set; }

        [Required(ErrorMessage = "يرجى اختيار النوع")]
        public int? SingleTypeId { get; set; }

        public int Strike { get; set; }

        public DateTime Date { get; set; }

        [Required]
        public decimal Price { get; set; }

        public string? Notes { get; set; } 
        public string? TypeContent { get; set; }

        public decimal PurcherPrice { get; set; }

        public string? SymbolName { get; set; }
        public string? SingleTypeName { get; set; } 
        public Symbol? Symbol { get; set; }
        public SingleType? SingleType { get; set; } 

        public List<SelectListItem>? TypeDrop { get; set; }
        public List<SelectListItem>? SymbolDrop { get; set; }
     }
}
