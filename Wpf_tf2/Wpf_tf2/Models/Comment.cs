namespace tf2_database.Models
{
    public class Comment
    {
        public int Id { get; set; }
        public int MatchId { get; set; }
        public string AuthorName { get; set; } = "";
        public string Content { get; set; } = "";
        public DateTime CreatedAt { get; set; }
        public string DateDisplay => CreatedAt.ToString("dd MMM yyyy HH:mm");
    }
}
