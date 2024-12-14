using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TopOptions.Models.ViewModels.HomePage
{
    public class ProductsHomePageVm
    {
        public int Id { get; set; } 
        public string Name { get; set; }
        public string LogoPath { get; set; }
        public string Description { get; set; }
		public string Active { get; set; }
		public string Link { get; set; }

	}
}
