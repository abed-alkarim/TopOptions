using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TopOptions.Models.DTOs.UrgentAlerts
{
    public class CreateUrgentAlertDto
    {
        [Required]
        public string MessageContent { get; set; }
        public string bg_Color { get; set; }

        [Required] 
        public DateTime StartFrom { get; set; }

        [Required] 
        public DateTime EndIn { get; set; }
    }
}
