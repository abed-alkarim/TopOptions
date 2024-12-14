using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TopOptions.Models.Enums;

namespace TopOptions.Models.DTOs.SingleRecommendation
{
   public class UpdateSingleRecommendationDto : CreateSingleRecommendationDto
    {

        public int Id { get; set; }
        public ProductStatus ProductStatus { get; set; }
    }
}
