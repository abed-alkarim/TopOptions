using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TopOptions.Models.DTOs.Ticket
{
   public class UpdateTicketDto: CreateTicketDto
    {
        public int Id { get; set; }
    }
}
