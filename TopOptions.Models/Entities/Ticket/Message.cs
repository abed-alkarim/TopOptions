using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TopOptions.Models.Enums;

namespace TopOptions.Models.Entities.Ticket
{
   public class Message:BaseEntity
    {
        [Key]
        public int Id { get; set; } 
        public Ticket Ticket { get; set; }
        public int TicketId { get; set; }
        public string Content { get; set; }
        public DateTime TimeSent { get; set; }
        public MassegeType MassegeType { get; set; }
        public string UserReplay { get; set; }
        

        public bool? IsReplay { get; set; }
    }
}
