namespace tf2_database.Models
{
    public class Player
    {
        public int Id { get; set; }
        public string Username { get; set; } = "";
        public string RealName { get; set; } = "";
        public string Country { get; set; } = "";
        public int? TeamId { get; set; }
        public string TeamName { get; set; } = "";
        public string Role { get; set; } = "";
        public string SteamProfile { get; set; } = "";
    }
}
