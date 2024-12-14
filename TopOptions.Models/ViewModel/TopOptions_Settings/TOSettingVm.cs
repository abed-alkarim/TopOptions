using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TopOptions.Models.Enums;

namespace TopOptions.Models.ViewModel.TopOptions_Settings
{
   public class TOSettingVm:BaseReturnVm
    { 
        public int Id { get; set; }
        public string DescriptionAr { get; set; }
        public SettingType Type { get; set; }
        public string Title { get; set; }
        public string TextDescriptionAr { get; set; }
    }
}
