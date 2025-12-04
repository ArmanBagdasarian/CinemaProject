using CinemaProject.BLL.Services.Interfaces;
using CinemaProject.BLL.ViewModels.User;
using CinemaProject.DAL.Entities;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.WebUtilities;
using System.Text;

namespace CinemaProject.WEB.Controllers
{
    public class UserController : Controller
    {
        private readonly IUserService _userService;
        private readonly UserManager<User> _userManager;
        private readonly SignInManager<User> _signInManager;
        private readonly IEmailSender _emailSender;
        public UserController(IUserService userService, UserManager<User> userManager, SignInManager<User> signInManager, IEmailSender emailSender)
        {
            _userService = userService;
            _userManager = userManager;
            _signInManager = signInManager;
            _emailSender = emailSender;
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

            createUser.UserName = createUser.Nickname;
            createUser.EmailConfirmed = true;//Change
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
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> SignIn(UserSignInVM signInUserVM)

        {
            if (!ModelState.IsValid)
            {
                return View(signInUserVM);
            }
            var data = await _userManager.FindByEmailAsync(signInUserVM.Email);
            var result = await _signInManager.PasswordSignInAsync(data.UserName, signInUserVM.Password, false, false);
            if (!result.Succeeded)
            {
                ViewBag.ErrorMessage = "Login or Password incorrect";
                return View(signInUserVM);
            }
            if (data.EmailConfirmed)
            {
                string _frontendUrl = "https://localhost:7278";
                var token = await _userManager.GenerateEmailConfirmationTokenAsync(data);
                var encodeToken = WebEncoders.Base64UrlEncode(Encoding.UTF8.GetBytes(token));
                var confirmationLink = $"{_frontendUrl}/confirm-email?userId={data.Id}&token={encodeToken}";
                await _emailSender.EmailSendAsync(data.Email, "Access confirmation", $"<p>To confirm your email, please click the following link: <a href='{confirmationLink}'>Confirm Email</a></p>");
               return RedirectToAction("ConfirmationPage");
            }
            return RedirectToAction("HomePage");
        }
        [HttpGet("confirm-email")]
        public async Task<IActionResult> ConfirmEmail(string userId, string token)
        {
            var user = await _userManager.FindByIdAsync(userId);
            if (user == null) return BadRequest("User not exist");

            var decodedToken = Encoding.UTF8.GetString(WebEncoders.Base64UrlDecode(token));

            var result = await _userManager.ConfirmEmailAsync(user, decodedToken);
            if (result.Succeeded)
                return Ok("Email is confirm");

            return BadRequest("Confirmation deny");
        }
        [HttpGet]

        public async Task<IActionResult> ConfirmationPage()
        {
            return View();
        }
        [HttpGet]
        public IActionResult HomePage()
        {
            return View();
        }
    }
}

