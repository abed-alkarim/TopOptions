using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TopOptions.Models.DTOs.Plan
{
   public  class UpdateProductPlanDto: CreateProductPlanDto
    {
        public int Id { get; set; }
    }
}
