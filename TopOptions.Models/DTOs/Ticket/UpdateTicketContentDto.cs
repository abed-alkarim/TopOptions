using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TopOptions.Models.DTOs.Ticket
{
   public class UpdateTicketContentDto : CreateTicketContentDto
    {
        public int Id { get; set; }
    }
}
