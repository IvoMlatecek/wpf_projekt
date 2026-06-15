namespace tf2_database.Models
{
    public class MatchPlayer
    {
        public int Id { get; set; }
        public int MatchId { get; set; }
        public int PlayerId { get; set; }
        public int TeamId { get; set; }
        public string PlayerUsername { get; set; } = "";
        public string TeamName { get; set; } = "";
        public int Kills { get; set; }
        public int Deaths { get; set; }
        public int Assists { get; set; }
        public string KDA => $"{Kills}/{Deaths}/{Assists}";
    }
}
