using CinemaProject.BLL.ViewModels.Award;
using CinemaProject.BLL.ViewModels.Country;
using CinemaProject.DAL.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CinemaProject.BLL.ViewModels.Person
{
    public class PersonVM
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string SurName { get; set; }
        public float? Height { get; set; }
        public string? Biography { get; set; }
        public List<int> AwardsId { get; set; }
        public DateOnly? DOB { get; set; }
        public int? CountryOfBirthId { get; set; }
        public string? CityOfBirth { get; set; }
        public string? ImageFile { get; set; }
        public List<MoviePerson> MoviePeople { get; set; }
    }
}
