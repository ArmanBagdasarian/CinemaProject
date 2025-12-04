namespace CinemaProject.DAL.Entities
{
    public class Review
    {
        public int Id { get; set; }
        public int UserId { get; set; }
        public User User { get; set; }
        public int MovieId { get; set; }
        public Movie Movie { get; set; }
        public string Title { get; set; }
        public string Description { get; set; }
        public int Rate { get; set; }
        public DateTime DateOfComment { get; set; }
        public DateTime DateOfCommentUpdate { get; set; }
    }
}
