using Microsoft.AspNetCore.Http;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TopOptions.Models.DTOs.SocialMedia
{
    public class CreateSocialMediaDto
    {
       
        public IFormFile Logo { get; set; }
        public string Name { get; set; }
        public string UrlName { get; set; }
    }
}
