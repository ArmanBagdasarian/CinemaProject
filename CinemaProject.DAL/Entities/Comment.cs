namespace CinemaProject.DAL.Entities
{
    public class Comment
    {
        public int Id { get; set; }
        public int UserId { get; set; }
        public User User { get; set; }
        public string Description { get; set; }
        public News News { get; set; }
        public int NewsId { get; set; }
        public DateTime DateOfComment { get; set; }
        public DateTime DateOfCommentUpdate { get; set; }
    }
}
