using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TopOptions.Models.ViewModel.HomePage;

namespace TopOptions.Models.ViewModel
{
    public class products
    {
    }
    public class AnaVm : BaseProductVm
    { 
        public string Subject { get; set; }
        public string Content { get; set; }
    }

    public class SstocksVm : BaseProductVm
    { 
        public string Content { get; set; }
        public decimal SellingPrice { get; set; }
    }

    public class StrategicVm : BaseProductVm
    { 
        public string Details { get; set; }
        public double Price { get; set; }
    }

    public class SingleVm : BaseProductVm
    {  
        public int Strike { get; set; }
        public DateTime? Date { get; set; }
        public double Price { get; set; }
        public string? Notes { get; set; }
    }
}
