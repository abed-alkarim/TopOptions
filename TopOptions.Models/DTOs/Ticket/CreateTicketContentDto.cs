using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TopOptions.Models.DTOs.Ticket
{
   public class CreateTicketContentDto
    {
        [Required]
        public string Massege { get; set; }
        public int ticketid { get; set; }
        public string EmailUser { get; set; }
        public bool IsActive { get; set; }
        public DateTime TimeSent { get; set; }
        public DateTime TicketStatus { get; set; }
        public bool? IsReplay { get; set; }
        public string CreateBy { get; set; }

    }
}
