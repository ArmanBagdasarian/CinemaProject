using CinemaProject.BLL.Services;
using CinemaProject.BLL.Services.Interfaces;
using CinemaProject.BLL.ViewModels.Country;
using Microsoft.AspNetCore.Mvc;
using System.Threading.Tasks;

namespace CinemaProject.WEB.Areas.Admin.Controllers
{ [Area("Admin")]
    public class CountryAdminController : Controller
    {
       
        private readonly ICountryService _countryService;
        private readonly IWebHostEnvironment _webHostEnvironment;
        private readonly IImageFileService _imageFileService;
       
        public CountryAdminController(ICountryService countryService, IWebHostEnvironment webHostEnvironment, IImageFileService imageFileService)
        {
            _countryService = countryService;
            _webHostEnvironment = webHostEnvironment;
            _imageFileService = imageFileService;
        }

        public async Task<IActionResult> MainPage()
        {
            var data = await _countryService.GetAllAsync();
            return View(data);
        }
        [HttpGet]
        public IActionResult CreateModel()
        {
            return View();
        }
        [HttpPost]
        public async Task<IActionResult> CreateModel(CountryVM model,IFormFile mainImage)
        {
            var savePath = $"{_webHostEnvironment.WebRootPath}/images/countries/";
            if (mainImage !=null)
            {
                string fileName = Guid.NewGuid().ToString() + System.IO.Path.GetExtension(mainImage.FileName);
                using var fileStream = new FileStream(savePath + fileName,FileMode.Create);
                await mainImage.CopyToAsync(fileStream);
                model.ImageFile = fileName;
            }
            await _countryService.CreateAsync(model);
            return RedirectToAction("MainPage");
        }
        [HttpGet]
        public async Task<IActionResult> GetModelById(int Id)
        {
            var data = await _countryService.GetByIdAsync(Id);
            return View(data);
        }
        [HttpGet]
        public async Task<IActionResult> DeleteModel(int Id)
        {
            await _countryService.DeleteAsync(Id);
            return RedirectToAction("MainPage");
        }
        [HttpGet]
        public async Task<IActionResult> UpdateModel(int Id)
        {
            var data = await _countryService.GetByIdAsync(Id);
            return View(data);
        }
        [HttpPost]
        public async Task<IActionResult> UpdateModel(CountryVM model, IFormFile mainImage)
        {
            if (mainImage != null)
            {
                var imageResult = await _imageFileService.CreateImage(_webHostEnvironment, mainImage, "countries");
                model.ImageFile = imageResult;
            }
            var data = await _countryService.UpdateAsync(model);
            return RedirectToAction("MainPage");
        }
    }
}
