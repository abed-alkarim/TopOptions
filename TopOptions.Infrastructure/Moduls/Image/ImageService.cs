
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Options;
using System;
using System.IO;
using System.Threading.Tasks;
using TopOptions.Infrastructure.Moduls.Image;
using TopOptions.Models.General.ImageSettings;

public class ImageService : IImageService
{
    private readonly ImageSettings _imageSettings;
    private readonly IWebHostEnvironment _env;
    private readonly IHttpContextAccessor _httpContextAccessor;
    private readonly IConfiguration _config;


    public ImageService(IOptions<ImageSettings> imageSettings , IConfiguration config, IWebHostEnvironment env , IHttpContextAccessor httpContextAccessor)
    {
        _imageSettings = imageSettings.Value;
        _httpContextAccessor = httpContextAccessor;
        _env = env;
    }

    public async Task<string> Save(IFormFile file, string Foldername)
    {
        string fileFullPath = null;

        if (file != null && file.Length > 0)
        {
            var uploadPath = Path.Combine(_env.WebRootPath, "top-options-images");

            if (file.Length > 0)
            {
                var fileName = Guid.NewGuid().ToString().Replace("-", "") + Path.GetExtension(file.FileName);
                uploadPath = Path.Combine(uploadPath, fileName);
                fileFullPath = Path.Combine("/top-options-images/", fileName);

                var dir = Path.GetDirectoryName(uploadPath);
                Directory.CreateDirectory(dir);

                using (var fileStream = new FileStream(uploadPath, FileMode.Create))
                {
                    await file.CopyToAsync(fileStream);
                }
            }
        }

        return fileFullPath;
    }
}
 