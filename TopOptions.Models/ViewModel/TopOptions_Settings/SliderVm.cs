using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TopOptions.Models.ViewModel.TopOptions_Settings
{
    public class SliderVm: BaseReturnVm
    {
        public int Id { get; set; }
        public string ImgPath { get; set; }
        public string ImgDescription { get; set; }
        public string ImgTitle { get; set; }
        public string ButtonName { get; set; }
        public string ButtonLink { get; set; }

    }
}
