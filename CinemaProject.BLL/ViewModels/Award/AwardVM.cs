using CinemaProject.DAL.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CinemaProject.BLL.ViewModels.Award
{
    public class AwardVM
    {
        public int Id { get; set; }
        public int? MovieId { get; set; }
        public int? PersonId { get; set; }
        public int? Year { get; set; }
    }
}
