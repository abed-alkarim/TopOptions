using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TopOptions.Models.Entities.Links
{
   public class SocialLinks:BaseEntity
    {

        [Key]
        public int Id { get; set; } 
        public string Logo { get; set; }
        public string Name { get; set; } 
        public string UrlName { get; set; }

    }
}
