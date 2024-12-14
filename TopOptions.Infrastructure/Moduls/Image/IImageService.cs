
using Microsoft.AspNetCore.Http;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TopOptions.Infrastructure.Moduls.Image
{
    public interface IImageService
    {
        public Task<string> Save(IFormFile file, string Foldername);
    }
}
