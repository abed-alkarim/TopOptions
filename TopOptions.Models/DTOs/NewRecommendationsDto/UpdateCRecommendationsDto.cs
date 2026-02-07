using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TopOptions.Models.Enums;

namespace TopOptions.Models.DTOs.NewRecommendationsDto
{
   public class UpdateCRecommendationsDto: CreateCRecommendationsDto
    {
        public ProductStatus ProductStatus;

        public int Id { get; set; }
        public string? SideName { get; set; }
    }
}
