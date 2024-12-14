using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TopOptions.Models.ViewModels.HomePage
{
    public class CategoryPageVm
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string LogoPath { get; set; }
        public List<SubCategoryPageVm> SubCategories { get; set; }

    }
    public class SubCategoryPageVm
    {
        public int Id { get; set; }
        public string Name { get; set; }
    }
}
