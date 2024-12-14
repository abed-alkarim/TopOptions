using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TopOptions.Models.Entities.Analysis
{
  public  class Analysis:BaseEntity
    {

        [Key]
        public int Id { get; set; } 
        public string Subject { get; set; }
        public string Content { get; set; }
        public string ImgUrl { get; set; } 
        public string ImgUrl2 { get; set; } 
        public string ImgUrl3 { get; set; }


        public string ImgUrlContent { get; set; }
        public string ImgUrl2Content { get; set; }
        public string ImgUrl3Content { get; set; }
        public string Type { get; set; }

    }
}
