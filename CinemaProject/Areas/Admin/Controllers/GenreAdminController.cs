using CinemaProject.BLL.Services;
using CinemaProject.BLL.Services.Interfaces;
using CinemaProject.BLL.ViewModels.Genre;
using Microsoft.AspNetCore.Mvc;
using System.Threading.Tasks;

namespace CinemaProject.WEB.Areas.Admin.Controllers
{
    [Area("Admin")]
    public class GenreAdminController : Controller
    {
        private readonly IGenreService _genreService;
        public GenreAdminController(IGenreService genreService)
        {
           _genreService = genreService;
        }
        public async Task<IActionResult> MainPage()
        {
            var data = await _genreService.GetAllAsync();
            return View(data);
        }
        [HttpGet]
        public IActionResult CreateModel()
        {
            return View();
        }
        [HttpPost]
        public async Task<IActionResult> CreateModel(GenreVM genreVM)
        {
            await _genreService.CreateAsync(genreVM);
            return RedirectToAction("MainPage");
        }
        [HttpGet]
        public async Task<IActionResult> GetModelById(int Id)//not used at this moment
        {
            var data = await _genreService.GetByIdAsync(Id);
            return View(data);
        }
        [HttpGet]
        public async Task<IActionResult> DeleteModel(int Id)
        {
            await _genreService.DeleteAsync(Id);
            return RedirectToAction("MainPage");
        }
        [HttpGet]
        public async Task<IActionResult> UpdateModel(int Id)
        {
            var data = await _genreService.GetByIdAsync(Id);
            return View(data);
        }
        [HttpPost]
        public async Task<IActionResult> UpdateModel(GenreVM model)
        {
            await _genreService.UpdateAsync(model);
            return RedirectToAction("MainPage");
        }
    }
}
