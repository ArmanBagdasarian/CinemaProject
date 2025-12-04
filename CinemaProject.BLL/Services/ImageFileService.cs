using CinemaProject.BLL.Services.Interfaces;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CinemaProject.BLL.Services
{
    public class ImageFileService : IImageFileService
    {
        public async Task<string> CreateImage (IWebHostEnvironment _webHostEnvironment,IFormFile mainImage,string folderName)
        {
            string savePath = $"{_webHostEnvironment.WebRootPath}/images/{folderName}/";
            if (mainImage != null)
            {
                string fileName = Guid.NewGuid().ToString() + System.IO.Path.GetExtension(mainImage.FileName);

                using var filestream = new FileStream(savePath + fileName, FileMode.Create);
                await mainImage.CopyToAsync(filestream);
                return fileName;
            }
            return null;
        }
    }
}
