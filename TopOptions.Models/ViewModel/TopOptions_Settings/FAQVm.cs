using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TopOptions.Models.ViewModel.TopOptions_Settings
{
   public class FAQVm: BaseReturnVm
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string Answer { get; set; }
    }
}
