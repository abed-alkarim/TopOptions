using Microsoft.AspNetCore.Http;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TopOptions.Models.DTOs.Analysis
{
   public class CreateAnalysisDto:BaseFieldDto
    {
        public string Subject { get; set; }
        public string Content { get; set; }
        public string Type { get; set; }
        public IFormFile ImgUrl { get; set; }
        public IFormFile? ImgUrl2 { get; set; }
        public IFormFile? ImgUrl3 { get; set; }
        public string ImgUrlContent { get; set; }
        public string ImgUrl2Content { get; set; }
        public string ImgUrl3Content { get; set; }

    }
}
