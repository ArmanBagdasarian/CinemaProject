using Microsoft.AspNetCore.Mvc;

namespace CinemaProject.API.Controllers
{
    public class MovieAPI_sController : Controller
    {
        public IActionResult GetMovies()
        {
            using (HttpClient client = new HttpClient())
            {
                
            }
                return View();
        }
    }
}
