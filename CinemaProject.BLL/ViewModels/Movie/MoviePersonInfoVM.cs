using CinemaProject.DAL.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CinemaProject.BLL.ViewModels.Movie
{
    public class MoviePersonInfoVM
    {
        public int MovieId { get; set; }
        public int PersonId { get; set; }
        public MovieRole MovieRole { get; set; }
        public string PersonName { get; set; }
        public string PersonSurName { get; set; }
    }
}
