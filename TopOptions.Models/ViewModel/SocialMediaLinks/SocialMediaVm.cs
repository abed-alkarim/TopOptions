using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TopOptions.Models.ViewModel.SocialMediaLinks
{
  public  class SocialMediaVm:BaseReturnVm
    {
        public int Id { get; set; }

        public string Logo { get; set; }
        public string Name { get; set; }
        public string UrlName { get; set; }
    }
}
