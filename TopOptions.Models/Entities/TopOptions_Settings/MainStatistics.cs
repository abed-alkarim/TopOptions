using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TopOptions.Models.Entities.Settings
{
    public class MainStatistics
    {
        [Key]
        public int Id { get; set; }
        public int ProductCount { get; set; } 

    }
}
