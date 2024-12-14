using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks; 

namespace TopOptions.Models.ViewModel
{
   public class BaseReturnVm  
    {
        public bool IsActive { get; set; }
        public string CreatedAt { get; set; }
        public string CreatedBy { get; set; }
    }
}
