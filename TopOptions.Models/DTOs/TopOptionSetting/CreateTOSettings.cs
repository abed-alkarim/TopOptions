using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TopOptions.Models.Enums;

namespace TopOptions.Models.DTOs.TopOptionSetting
{
   public class CreateTOSettings
    {
        public string DescriptionAr { get; set; }
        public SettingType Type { get; set; }
        public string Title { get; set; }
        public string TextDescriptionAr { get; set; }
    }
}
