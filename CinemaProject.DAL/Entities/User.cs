using Microsoft.AspNetCore.Identity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Principal;
using System.Text;
using System.Threading.Tasks;

namespace CinemaProject.DAL.Entities
{
    public class User:IdentityUser
    {
        public DateOnly DOB { get; set; }
        public string Nickname { get; set; }
        public string? Avatar { get; set; }
    }
}
