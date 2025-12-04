using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CinemaProject.DAL.Entities
{
    public class AwardType
    { 
        public int Id { get; set; }    
        public string Name { get; set; }
        public string? Description { get; set; }
        public string? ImageFile { get; set; }
        public List<Award> Awards { get; set; } 
    } 
}
