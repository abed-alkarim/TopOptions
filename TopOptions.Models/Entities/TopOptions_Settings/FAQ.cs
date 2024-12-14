using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TopOptions.Models.Entities;

namespace TopOptions.Models.Entities.Settings
{
    public class FAQ : BaseEntity
    {
        [Key]
        public int Id { get; set; }
        public string Name { get; set; } 
        public string Answer { get; set; } 
    }
}
