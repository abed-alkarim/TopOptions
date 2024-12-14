using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TopOptions.Models.Enums;

namespace TopOptions.Models.ViewModel.Ticket
{
    public class TicketContentHomePageVm:BaseReturnVm
    {
        public int Id { get; set; }
        public int TicketId { get; set; }
        public TicketHomePageVm TicketVm { get; set; }
        public string UserName { get; set; }
        public string Subject { get; set; }
        public string TicketStatus { get; set; }
        public DateTime TimeSent { get; set; }
        public string MessageContent { get; set; }
        public bool? IsReplay { get; set; }
        public string MainTicketStatus { get; set; }


    }
}
