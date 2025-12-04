using CinemaProject.BLL.Services;
using CinemaProject.BLL.Services.Interfaces;
using CinemaProject.BLL.ViewModels.User;
using CinemaProject.DAL.Entities;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;

namespace CinemaProject.WEB.Areas.Admin.Controllers
{
    [Area("Admin")]
    public class UserAdminController : Controller
    {
        private readonly IUserService _userService;
        private readonly UserManager<User> _userManager;
        private readonly SignInManager<User> _signInManager;
        public UserAdminController(IUserService userService,UserManager<User> userManager, SignInManager<User> signInManager)
        {
            _userService = userService;
            _userManager = userManager;
            _signInManager = signInManager;
        }
        [HttpGet]
        public IActionResult CreateModel()
        {
            return View();
        }
        [HttpPost]
        public async Task<IActionResult> CreateModel(User createUser, string password)
        {

            if (!ModelState.IsValid)
            {
                return View(createUser);
            }
            var result = await _userManager.CreateAsync(createUser, password);
            if (!result.Succeeded)
            {
                ViewBag.ErrorMessage = "Something went wrong";
                return View(createUser);
            }
            return RedirectToAction("HomePage");
        }
        [HttpGet]
        public IActionResult SignIn()
        {
            Console.WriteLine("test");
            return View();
        }

        [HttpPost]
        //[ValidateAntiForgeryToken]//Do not need for Admin Area
        public async Task<IActionResult> SignIn(UserSignInVM signInUserVM)
        {
            return RedirectToAction("HomePageAdmin");
            if (!ModelState.IsValid)
            {
                return View(signInUserVM);
            }
            var data = await _userManager.FindByEmailAsync(signInUserVM.Email);
            var result = data != null ? await _signInManager.PasswordSignInAsync(data.UserName, signInUserVM.Password, false, false) : Microsoft.AspNetCore.Identity.SignInResult.Failed;
            if (!result.Succeeded)
            {
                ViewBag.ErrorMessage = "Login or Password incorrect";
                return View(signInUserVM);
            }
            return RedirectToAction("HomePageAdmin");
        }
        [HttpGet]
        public IActionResult HomePageAdmin()
        {
            return View();
        }
    }
}
