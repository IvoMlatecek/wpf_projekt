namespace tf2_database.Models
{
    public class Match
    {
        public int Id { get; set; }
        public int Team1Id { get; set; }
        public int Team2Id { get; set; }
        public string Team1Name { get; set; } = "";
        public string Team2Name { get; set; } = "";
        public int ScoreTeam1 { get; set; }
        public int ScoreTeam2 { get; set; }
        public DateTime MatchDate { get; set; }
        public string Map { get; set; } = "";
        public string Tournament { get; set; } = "";
        public string VideoUrl { get; set; } = "";
        public int? CasterId { get; set; }
        public string CasterName { get; set; } = "";

        public string ScoreDisplay => $"{ScoreTeam1} - {ScoreTeam2}";
        public string DateDisplay => MatchDate.ToString("dd MMM yyyy");
    }
}
