using CinemaProject.BLL.Services.Interfaces;
using CinemaProject.BLL.ViewModels.Movie;
using CinemaProject.DAL.Entities.Filter;
using CinemaProject.DAL.Enums;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace CinemaProject.WEB.Areas.Admin.Controllers
{
    [Area("Admin")]
    public class MovieAdminController : Controller
    {
        private readonly IMovieService _movieService;
        private readonly IWebHostEnvironment _webHostEnvironment;
        private readonly IImageFileService _imageFileService;
        private readonly IGenreService _genreService;
        private readonly ICountryService _countryService;
        private readonly IPersonService _personService;
        private readonly IAwardService _awardService;
        public MovieAdminController(IMovieService movieService, IWebHostEnvironment webHostEnvironment, IImageFileService imageFileService, IGenreService genreService, ICountryService countryService, IPersonService personService, IAwardService awardService)
        {
            _movieService = movieService;
            _webHostEnvironment = webHostEnvironment;
            _imageFileService = imageFileService;
            _genreService = genreService;
            _countryService = countryService;
            _personService = personService;
            _awardService = awardService;
        }
        public async Task<IActionResult> MainPage(FilterMovie filterMovie, int currentPage = 1, int pageSize = 1)
        {
            ViewBag.CountriesVB = await _countryService.GetAllAsync();
            ViewBag.GenresVB = await _genreService.GetAllAsync();

            if (filterMovie.MinYear != 0 && filterMovie.MaxYear != 0 && filterMovie.MinYear > filterMovie.MaxYear)
            {
                ViewBag.YearError = "Min Year value could not be more than Max Year";
                var emptyData = await _movieService.GetAllAsync(new FilterMovie(), currentPage, pageSize);
                return View(emptyData);
            }

            ViewBag.SelectedCountries = filterMovie.CountriesIds;
          /*  ViewBag.CountryQueryString = String.Join("& CountriesIds=", filterMovie.CountriesIds);*///improve
            ViewBag.SelectedGenres = filterMovie.GenresIds;
            ViewBag.PageSize = pageSize;
            ViewBag.MovieName = filterMovie.Name;
            ViewBag.MinYear = filterMovie.MinYear;
            ViewBag.MaxYear = filterMovie.MaxYear;

            var data = await _movieService.GetAllAsync(filterMovie, currentPage, pageSize);
            return View(data);
        }
        [HttpGet]
        public async Task<IActionResult> CreateModel()
        {
            ViewBag.Countries = await _countryService.GetAllAsync();
            ViewBag.GenresVB = await _genreService.GetAllAsync();
            ViewBag.AgeRatingsVB = new SelectList(Enum.GetValues(typeof(AgeRating)));
            return View();
        }
        [HttpPost]
        public async Task<IActionResult> CreateModel(MovieVM model, IFormFile mainImage)
        {
            var imageResult = await _imageFileService.CreateImage(_webHostEnvironment, mainImage, "movies");
            if (imageResult == null)
            {
                return View(model);
            }
            model.ImageFile = imageResult;
            await _movieService.CreateAsync(model);
            return RedirectToAction("MainPage");
        }
        [HttpGet]
        public async Task<IActionResult> AddAward(int Id)
        {
            ViewBag.MovieId = Id;
            var data = await _awardService.GetAllTypeAsync();
            return View(data);
        }
        [HttpPost]
        public async Task<IActionResult> AddAward(int awardId, int movieId, int year)
        {
            await _movieService.AddAward(awardId, movieId, year);
            return RedirectToAction("GetModelById", new { Id = movieId });
        }
        [HttpGet]
        public async Task<IActionResult> AddPerson(int Id)
        {
            ViewBag.PersonRole = new SelectList(Enum.GetValues(typeof(MovieRole)));
            ViewBag.MovieId = Id;
            var data = await _personService.GetAllAsync();
            return View(data);
        }
        [HttpPost]
        public async Task<IActionResult> AddPerson(MoviePersonVM model)
        {
            await _movieService.AddPerson(model);
            return RedirectToAction("GetModelById", new { Id = model.MovieId });
        }

        [HttpGet]
        public async Task<IActionResult> GetModelById(int Id)
        {
            var data = await _movieService.GetByIdAsync(Id);
            if (data == null)
            {
                return NotFound();//create 404 page 
            }
            return View(data);
        }
        //[HttpDelete] why not work with delete
        [HttpGet]
        public async Task<IActionResult> DeleteModel(int Id)
        {
            await _movieService.DeleteAsync(Id);
            return RedirectToAction("MainPage");
        }

        [HttpGet]
        public async Task<IActionResult> UpdateModel(int Id)
        {

            var data = await _movieService.GetByIdAsync(Id);
            if (data == null)
            {
                return NotFound();//create 404 page 
            }
            ViewBag.AgeRatingsVB = new SelectList(Enum.GetValues(typeof(AgeRating)));
            ViewBag.Countries = await _countryService.GetAllAsync();
            ViewBag.GenresVB = await _genreService.GetAllAsync();
            return View(data);
        }

        [HttpPost]
        public async Task<IActionResult> UpdateModel(MovieVM model, IFormFile mainImage)
        {
            if (mainImage != null)
            {
                var imageResult = await _imageFileService.CreateImage(_webHostEnvironment, mainImage, "movies");
                model.ImageFile = imageResult;
            }
            _ = await _movieService.UpdateAsync(model);
            return RedirectToAction("GetModelById", new { model.Id });
        }
    }
}
