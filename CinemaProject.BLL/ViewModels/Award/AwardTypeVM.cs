using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CinemaProject.BLL.ViewModels.Award
{
    public class AwardTypeVM
    {   public int Id { get; set; }
        public string Name { get; set; }
        public string? Description { get; set; }
        public string? ImageFile { get; set; }
        public int? Year { get; set; }
    }
}
