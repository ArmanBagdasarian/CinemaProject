namespace CinemaProject.DAL.Entities
{
    public class Person
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string SurName { get; set; }
        public float? Height { get; set; }
        public string? Biography { get; set; }
        public List<Award> Awards { get; set; }
        public DateOnly? DOB { get; set; }
        public int CountryOfBirthId { get; set; }
        public Country? CountryOfBirth { get; set; }
        public string? CityOfBirth { get; set; }
        public string? ImageFile { get; set; }
        public List<MoviePerson> MoviePeople { get; set; }
    }
}
