using Microsoft.AspNetCore.Http;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TopOptions.Models.DTOs.Blog
{
   public class CreateBlogDto
    {
        public string Title { get; set; }
        public string Content { get; set; } 
        public string Url { get; set; }
        public IFormFile ImgUrl { get; set; }
        public string CategoryName { get; set; }

    }
}
