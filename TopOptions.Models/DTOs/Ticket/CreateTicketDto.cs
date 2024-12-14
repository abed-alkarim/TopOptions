using Microsoft.AspNetCore.Http;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TopOptions.Models.Enums;

namespace TopOptions.Models.DTOs.Ticket
{
  public class CreateTicketDto
    {
        public int TicketId { get; set; }

        [Required]
        public string Subject { get; set; }
        public string Importance { get; set; }
        public IFormFile img { get; set; }
        public TicketStatus TicketStatus { get; set; }
        public string Title { get; set; }

    }
}
