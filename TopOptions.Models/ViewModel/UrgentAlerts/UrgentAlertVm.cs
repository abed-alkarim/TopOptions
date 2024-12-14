using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TopOptions.Models.ViewModel.UrgentAlerts
{
    public class UrgentAlertVm : BaseReturnVm
    {
        public int Id { get; set; }
        public string MessageContent { get; set; }
        public string bg_Color { get; set; }
        public DateTime StartFrom { get; set; }
        public DateTime EndIn { get; set; }

    }
}
