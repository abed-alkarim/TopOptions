using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TopOptions.Models.Enums;

namespace TopOptions.Models.Entities.Ticket
{
   public class Ticket:BaseEntity
    {
        [Key]
        public  int Id { get; set; }
        public string ClientName { get; set; }
        public string Subject { get; set; }
        public TicketStatus TicketStatus { get; set; }
        public string Title { get; set; }
        public ImportanceType ImportanceType { get; set; }
        public string Img { get; set; }

        public virtual List<Message> Messages { get; set; } 
    }
}
