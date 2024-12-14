using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TopOptions.Models.Enums;

namespace TopOptions.Models.ViewModel.Ticket
{
   public class TicketHomePageVm:BaseReturnVm
    { 
        public int Id { get; set; }
        public string UserName { get; set; }
        public string Subject { get; set; }
        public TicketStatus TicketStatus { get; set; }
        public string Title { get; set; }
        public string Img { get; set; }


    }
}
