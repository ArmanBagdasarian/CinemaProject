using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CinemaProject.DAL.Entities
{
    public class News
    {
        public int Id { get; set; }
        public string Title { get; set; }
        public string Description { get; set; }
        public string? ImageFile { get; set; }
        public List<Comment> Comments { get; set; }
        public DateTime CreateDate { get; set; }
    }
}
