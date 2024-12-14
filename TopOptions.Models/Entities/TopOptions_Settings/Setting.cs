using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TopOptions.Models.Entities;

namespace TopOptions.Models.Entities
{
   public  class Setting:BaseEntity
    {
        [Key]
        public int Id { get; set; } 
        public string FacebookLink { get; set; }
        public string InstgramLink { get; set; }
        public string TwitterLink { get; set; }
        public string SnapchatLink { get; set; }
        public string TelegramLink { get; set; }
        public string PhoneNumber { get; set; }
        public string SupportEmail { get; set; }   


   
    }
}
