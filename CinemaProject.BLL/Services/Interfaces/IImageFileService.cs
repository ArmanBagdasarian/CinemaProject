using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CinemaProject.BLL.Services.Interfaces
{
    public interface IImageFileService
    {
        public  Task<string> CreateImage(IWebHostEnvironment _webHostEnvironment, IFormFile mainImage, string folderName);
    }
}
