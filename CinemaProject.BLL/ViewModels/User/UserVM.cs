using System.ComponentModel.DataAnnotations;

namespace CinemaProject.BLL.ViewModels.User
{
    public class UserVM
    {
        [Required(ErrorMessage = "Enter your Nickname")]
        public string Nickname { get; set; }
       
        [Required(ErrorMessage = "Enter your Email")]
        [DataType(DataType.EmailAddress,ErrorMessage = "Invalid email address")]
        public string Email { get; set; }
        
        [Required(ErrorMessage = "Enter your Password")]
        [DataType(DataType.Password)]
        public string Password { get; set; }
       
        [Required(ErrorMessage = "Enter your Password confirmation")]
        [Compare("Password", ErrorMessage = "The passwords do not match")]
        [DataType(DataType.Password)]
        public string PasswordConfirm { get; set; }
       
        [Required(ErrorMessage = "Enter your DOB")]
        public DateOnly DOB { get; set; }
        public string? Avatar { get; set; }
    }
}
