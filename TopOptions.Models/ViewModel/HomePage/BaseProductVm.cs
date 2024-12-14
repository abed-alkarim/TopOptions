using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TopOptions.Models.Enums;

namespace TopOptions.Models.ViewModel.HomePage
{
   public class BaseProductVm
    {
        public int Id { get; set; }
        public string SymbolName { get; set; }
        public string TypeName { get; set; }
        public ProductStatus ProductStatus { get; set; }
        public DateTime CreatedAt { get; set; }
    }
}
