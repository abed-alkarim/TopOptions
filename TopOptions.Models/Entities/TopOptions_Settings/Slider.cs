using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TopOptions.Models.Entities.TopOptions_Settings
{
   public class Slider:BaseEntity
    {
        [Key]
        public int Id { get; set; }
        public string ImgPath { get; set; }
        public string Img_Title { get; set; }
        public string Img_Description { get; set; }
        public string ButtonName  { get; set; }
        public string ButtonLink { get; set; }

    }
}
