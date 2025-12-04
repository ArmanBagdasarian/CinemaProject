using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CinemaProject.BLL.ViewModels.User
{
    public class UserInfoVM
    {
        public int Id { get; set; }
        public string NickName { get; set; }
        public DateOnly DOB { get; set; }
        public string Avatar { get; set; }
    }
}
