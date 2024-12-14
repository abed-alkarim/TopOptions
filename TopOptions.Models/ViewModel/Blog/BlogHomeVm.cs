using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TopOptions.Models.ViewModel.Blog
{
   public class BlogHomeVm
    {
        public List<TopOptions.Models.Entities.Blog.Blog> BlogList { get; set; }
        public TopOptions.Models.Entities.Blog.Blog Blog { get; set; }
    }
}
