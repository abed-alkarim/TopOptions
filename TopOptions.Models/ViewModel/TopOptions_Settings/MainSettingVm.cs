using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TopOptions.Models.ViewModel.TopOptions_Settings
{
    public class MainStatisticsVm: BaseReturnVm
    {
        public int Id { get; set; }
        public int CategoryCount { get; set; }
        public int SubCategoryCount { get; set; }
        public int ProductCount { get; set; }

    }
}
