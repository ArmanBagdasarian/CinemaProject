using CinemaProject.DAL.Enums;

namespace CinemaProject.DAL.Entities
{
    public class Movie
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public AgeRating? AgeRating { get; set; }
        public int? YearOfProduction { get; set; }
        public double? Rating { get; set; }
        public TimeSpan? Duration { get; set; }
        public decimal? Budget { get; set; }
        public decimal? GrossUSA { get; set; }
        public decimal? GrossWorldwide { get; set; }
        public DateOnly? ReleaseDate { get; set; }
        public string? Description { get; set; }
        public string? ImageFile { get; set; }
        public List<Review> Reviews { get; set; }
        public List<Award> Awards { get; set; }
        public List<MoviePerson> MoviePeople { get; set; }  //Director,Writer,Composer,Operator etc
        public List<MovieGenre> MovieGenres { get; set; }
        public List<MovieCountry> CountriesOfOrigin { get; set; }
    }
}
