using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TopOptions.Models.ViewModel;

namespace TopOptions.Models.ViewModels.Role
{
   public class RoleVm: BaseReturnVm
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string Permissions { get; set; }

    }
}
