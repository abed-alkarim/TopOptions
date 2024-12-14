using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TopOptions.Models.Enums;
using TopOptions.Models.ViewModel;

namespace TopOptions.Models.ViewModels.Category
{
    public class CategoryVm :BaseReturnVm
    {
		public int Id { get; set; }
		public string Name { get; set; }
        public ItemType ItemType { get; set; }
    }
}
