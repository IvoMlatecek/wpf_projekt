namespace tf2_database.Models
{
    public class Team
    {
        public int Id { get; set; }
        public string Name { get; set; } = "";
        public string LogoUrl { get; set; } = "";
        public string Country { get; set; } = "";
        public DateTime CreatedAt { get; set; }
    }
}
