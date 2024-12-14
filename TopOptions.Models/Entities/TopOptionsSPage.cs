using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TopOptions.Models.Enums;

namespace TopOptions.Models.Entities
{
  public  class TopOptionsSPage:BaseEntity
    {
        [Key]
        public int Id { get; set; } 
        public string Name { get; set; }
        public PageType? PageType { get; set; }


    }
}
