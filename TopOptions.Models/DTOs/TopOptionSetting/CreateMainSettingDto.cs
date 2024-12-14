using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TopOptions.Models.DTOs.TopOptionSetting
{
    public class CreateMainSettingDto
    {
     
        public int CategoryCount { get; set; }
        public int SubCategoryCount { get; set; }
        public int ProductCount { get; set; }
    }
}
