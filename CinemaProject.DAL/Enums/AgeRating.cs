using System.ComponentModel.DataAnnotations;

namespace CinemaProject.DAL.Enums
{
    public enum AgeRating
    {
        [Display(Name = "General Audiences")]
        G = 1,
        [Display(Name = "Parental Guidance Suggested")]
        PG = 2,
        [Display(Name = "Parents Strongly Cautioned")]
        PG13 = 3,
        [Display(Name = "Restricted")]
        R = 4,
        [Display(Name = "Adults Only")]
        NC17 = 5
    }
}
