using CinemaProject.BLL.Services;
using CinemaProject.BLL.Services.Interfaces;
using CinemaProject.BLL.ViewModels.Award;
using CinemaProject.BLL.ViewModels.Country;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using System.Threading.Tasks;

namespace CinemaProject.WEB.Areas.Admin.Controllers
{
    [Area("Admin")]
    public class AwardAdminController : Controller
    {

        private readonly IAwardService _awardService;
        private readonly IWebHostEnvironment _webHostEnvironment;
        private readonly IImageFileService _imageFileService;
        public AwardAdminController(IAwardService awardService, IWebHostEnvironment webHostEnvironment, IImageFileService imageFileService)
        {
            _awardService = awardService;
            _webHostEnvironment = webHostEnvironment;
            _imageFileService = imageFileService;
        }
        [HttpGet]
        public async Task<IActionResult> MainPage()
        {
            var data = await _awardService.GetAllTypeAsync();
            return View(data);
        }
        [HttpGet]
        public IActionResult CreateModel()
        {
            return View();
        }
        [HttpPost]
        public async Task<IActionResult> CreateModel(AwardTypeVM typeModel,IFormFile mainImage)
        {
            var imageResult = await _imageFileService.CreateImage(_webHostEnvironment, mainImage, "awards");
            typeModel.ImageFile = imageResult;
            await _awardService.CreateTypeAsync(typeModel);
            return RedirectToAction("MainPage");
        }
        [HttpGet]
        public async Task<IActionResult> GetModelById(int Id)
        {
            var data = await _awardService.GetTypeByIdAsync(Id);
            return View(data);
        }
        [HttpGet]
        public async Task<IActionResult> DeleteModel(int Id)
        {
            await _awardService.DeleteTypeAsync(Id);
            return RedirectToAction("MainPage");
        }
        [HttpGet]
        public async Task<IActionResult> UpdateModel(int Id)
        {
            var data = await _awardService.GetTypeByIdAsync(Id);
            return View(data);
        }
        [HttpPost]
        public async Task<IActionResult> UpdateModel(AwardTypeVM typeModel,IFormFile mainImage)
        {
            if (mainImage != null)
            {
            var imageResult = await _imageFileService.CreateImage(_webHostEnvironment, mainImage, "awards");
             typeModel.ImageFile = imageResult;
            }
                var data = await _awardService.UpdateTypeAsync(typeModel);
            return RedirectToAction("MainPage", new { Id = typeModel.Id });
        }
    }
}
