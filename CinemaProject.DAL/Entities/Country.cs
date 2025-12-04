using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CinemaProject.DAL.Entities
{
    public class Country
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string ImageFile { get; set; }
        public List<Person> PeopleCountries { get; set; }
        public List<MovieCountry> MovieCountries { get; set; }
     
        
        // public List<City> Cities { get; set; }
    }
    //public class City
    //{
    //    public int Id { get; set; }
    //    public string Name { get; set; }
    //    public int CountryId { get; set; }
    //    public Country Country { get; set; }
    //}
}
