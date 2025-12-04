using CinemaProject.BLL.ViewModels.Award;
using CinemaProject.BLL.ViewModels.Country;
using CinemaProject.BLL.ViewModels.Genre;
using CinemaProject.DAL.Entities;
using CinemaProject.DAL.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CinemaProject.BLL.ViewModels.Movie
{
    public class MovieInfoVM
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public AgeRating? AgeRating { get; set; }
        public int? YearOfProduction { get; set; }
        public List<CountryVM>? CountryOfOrigin { get; set; }
        public List<int>? CountryOfOriginIds { get; set; }
        public List<GenreVM>? Genres { get; set; }
        public List<int>? GenreIds { get; set; }
        public double? Rating { get; set; }
        public TimeSpan? Duration { get; set; }
        public decimal? Budget { get; set; }
        public decimal? GrossUSA { get; set; }
        public decimal? GrossWorldwide { get; set; }
        public DateOnly? ReleaseDate { get; set; }
        public string? Description { get; set; }
        public string? ImageFile { get; set; }
        public List<Review> Reviews { get; set; }
        public List<AwardTypeVM> Awards { get; set; }
        public List<MoviePersonInfoVM> MoviePeople { get; set; }  //Director,Writer,Composer,Operator etc
    }
}
