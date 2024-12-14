using Microsoft.AspNetCore.Http;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TopOptions.Models.DTOs.Slider
{
   public class CreateSliderDto
    {
        [Required]
        public IFormFile ImgPath { get; set; }
        public string Img_Title { get; set; }
        public string Img_Description { get; set; }
        public string ButtonName { get; set; }
        public string ButtonLink { get; set; }
    }
}
