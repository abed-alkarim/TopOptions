using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TopOptions.Models.Enums;

namespace TopOptions.Models.ViewModel.HomePage
{
  public  class HomePageViewModel:BaseReturnVm
    {

        public int Id { get; set; }
        public string Name { get; set; }
        public PageType PageType { get; set; }


    }
}
