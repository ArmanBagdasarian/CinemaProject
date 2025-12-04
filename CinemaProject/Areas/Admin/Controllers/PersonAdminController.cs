using CinemaProject.BLL.Services;
using CinemaProject.BLL.Services.Interfaces;
using CinemaProject.BLL.ViewModels.Movie;
using CinemaProject.BLL.ViewModels.Person;
using CinemaProject.DAL.Entities.Filter;
using CinemaProject.DAL.Enums;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace CinemaProject.WEB.Areas.Admin.Controllers
{
    [Area("Admin")]
    public class PersonAdminController : Controller
    {
        private readonly IPersonService _personService;
        private readonly IWebHostEnvironment _webHostEnvironment;
        private readonly IImageFileService _imageFileService;
        private readonly ICountryService _countryService;
        private readonly IAwardService _awardService;
        private readonly IMovieService _movieService;
        public PersonAdminController(IPersonService personService, IWebHostEnvironment webHostEnvironment, IImageFileService imageFileService, ICountryService countryService, IAwardService awardService, IMovieService movieService)
        {
            _personService = personService;
            _webHostEnvironment = webHostEnvironment;
            _imageFileService = imageFileService;
            _countryService = countryService;
            _awardService = awardService;
            _movieService = movieService;
        }

        public async Task<IActionResult> MainPage()
        {
            var data = await _personService.GetAllAsync();  
            return View(data);
        }
        [HttpGet]
        public async Task<IActionResult> AddAward(int Id)
        {
            ViewBag.PersonId = Id;
            var data = await _awardService.GetAllTypeAsync();
            return View(data);
        }
        [HttpPost]
        public async Task<IActionResult> AddAward(int awardId, int personId, int year)
        {
            await _personService.AddAward(awardId, personId, year);
            return RedirectToAction("GetModelById", new { Id = personId });
        }
        [HttpGet]
        public async Task<IActionResult> AddMovie(int Id)
        {
            ViewBag.PersonRole = new SelectList(Enum.GetValues(typeof(MovieRole)));
            ViewBag.PersonId = Id;
            var data = await _movieService.GetAllAsync();
            return View(data);
        }
        [HttpPost]
        public async Task<IActionResult> AddMovie(MoviePersonVM model)
        {
            await _personService.AddMovie(model);
            return RedirectToAction("GetModelById", new { Id = model.PersonId });
        }
        [HttpGet]
        public async Task<IActionResult> CreateModel()
        {
            ViewBag.Countries = await _countryService.GetAllAsync();
            return View();
        }
        [HttpPost]
        public async Task<IActionResult> CreateModel(PersonVM model, IFormFile mainImage)
        {
            var imageResult = await _imageFileService.CreateImage(_webHostEnvironment, mainImage, "people");
            if (imageResult == null)
            {
                return View(model);
            }

            model.ImageFile = imageResult;
            await _personService.CreateAsync(model);
            return RedirectToAction("MainPage");
        }

        [HttpGet]
        public async Task<IActionResult> GetModelById(int Id)
        {
            var data = await _personService.GetByIdAsync(Id);
            return View(data);
        }
        //[HttpDelete] why not work with delete
        [HttpGet]
        public async Task<IActionResult> DeleteModel(int Id)
        {
            await _personService.DeleteAsync(Id);
            return RedirectToAction("MainPage");
        }

        [HttpGet]
        public async Task<IActionResult> UpdateModel(int Id)
        {
            var data = await _personService.GetByIdAsync(Id);
            return View(data);
        }

        [HttpPost]
        public async Task<IActionResult> UpdateModel(PersonVM model, IFormFile mainImage)
        {
            if (mainImage != null)
            {
                var imageResult = await _imageFileService.CreateImage(_webHostEnvironment, mainImage, "people");
                model.ImageFile = imageResult;
            }
            var data = await _personService.UpdateAsync(model);
            return RedirectToAction("GetModelById", new { Id = model.Id });
        }

    }
}
