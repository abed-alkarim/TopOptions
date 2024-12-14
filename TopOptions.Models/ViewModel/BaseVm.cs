using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TopOptions.Models.Enums; 

namespace TopOptions.Models.ViewModel
{
    public class BaseVm:BaseReturnVm
    {
       // Default Field
        public int? Id { get; set; }
        public string Name { get; set; }

        

           
    }
    //public class BaseCategoryVm
    //{
    //    public BaseCategoryVm()
    //    {
    //        SubCategoriesList = new List<BaseVm>();
    //        CatrgoryList = new List<BaseVm>();

    //    }
    //    public BaseVm Catrgory { get; set; }
    //    public List<BaseVm> CatrgoryList { get; set; }
    //    public List<BaseVm> SubCategoriesList { get; set; }
    //    public BaseVm SubCategories { get; set; }
    //}
}
