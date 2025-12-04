using Microsoft.VisualBasic;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CinemaProject.DAL.Entities
{
    public class Award
    {
        public int Id { get; set; }
        public int? MovieId { get; set; }
        public Movie Movie { get; set; }
        public int? PersonId { get; set; }
        public Person Person { get; set; }
        //public string Name { get; set; }
        //public string? Description { get; set; }
        public int? Year { get; set; }
        //public string? ImageFile { get; set; }
        public int AwardTypeId { get; set; }
        public AwardType AwardType { get; set; }
    }
}
