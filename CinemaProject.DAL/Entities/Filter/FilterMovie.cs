using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CinemaProject.DAL.Entities.Filter
{
    public class FilterMovie
    {
        public string Name { get; set;}
        public List<int> GenresIds { get; set;}
        public List<int> CountriesIds { get; set;}

        public int MinYear { get; set; }
        public int MaxYear { get; set; }

    }
}
