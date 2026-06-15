using MySql.Data.MySqlClient;
using System;
using System.Collections.Generic;
using tf2_database.Models;

namespace tf2_database.Data
{
    public class DatabaseService
    {
        // Connection string configured for your 'tf2_matches' database in XAMPP
        private const string ConnStr =
            "server=localhost;user=root;database=tf2_matches;port=3306;password=;Convert Zero Datetime=True;";

        private MySqlConnection GetConnection() => new MySqlConnection(ConnStr);

        // ── CONNECTION TEST ──────────────────────────────────────────────────────

        public bool TestConnection(out string errorMessage)
        {
            errorMessage = string.Empty;
            try
            {
                using var conn = GetConnection();
                conn.Open();
                return true;
            }
            catch (Exception ex)
            {
                errorMessage = ex.Message;
                return false;
            }
        }

        // ── ADMIN ────────────────────────────────────────────────────────────────

        public bool ValidateAdmin(string username, string password)
        {
            using var conn = GetConnection();
            conn.Open();
            var cmd = new MySqlCommand(
                "SELECT password_hash FROM admins WHERE username=@u", conn);
            cmd.Parameters.AddWithValue("@u", username);
            var stored = cmd.ExecuteScalar()?.ToString() ?? "";

            var input = BitConverter.ToString(
                System.Security.Cryptography.SHA256.HashData(
                    System.Text.Encoding.UTF8.GetBytes(password)))
                .Replace("-", "").ToLower();
            return stored == input;
        }

        // ── TEAMS (VERIFIED ALIGNMENT) ───────────────────────────────────────────

        public List<Team> GetAllTeams()
        {
            var list = new List<Team>();
            using var conn = GetConnection();
            conn.Open();
            using var r = new MySqlCommand(
                "SELECT * FROM teams ORDER BY name", conn).ExecuteReader();
            while (r.Read()) list.Add(MapTeam(r));
            return list;
        }

        public void AddTeam(Team t)
        {
            using var conn = GetConnection();
            conn.Open();
            var cmd = new MySqlCommand(
                "INSERT INTO teams (name, logo_url, country) VALUES(@n, @l, @c)", conn);
            cmd.Parameters.AddWithValue("@n", t.Name);
            cmd.Parameters.AddWithValue("@l", t.LogoUrl);
            cmd.Parameters.AddWithValue("@c", t.Country);
            cmd.ExecuteNonQuery();
        }

        public void UpdateTeam(Team t)
        {
            using var conn = GetConnection();
            conn.Open();
            var cmd = new MySqlCommand(
                "UPDATE teams SET name=@n, logo_url=@l, country=@c WHERE id=@id", conn);
            cmd.Parameters.AddWithValue("@n", t.Name);
            cmd.Parameters.AddWithValue("@l", t.LogoUrl);
            cmd.Parameters.AddWithValue("@c", t.Country);
            cmd.Parameters.AddWithValue("@id", t.Id);
            cmd.ExecuteNonQuery();
        }

        public void DeleteTeam(int id)
        {
            using var conn = GetConnection();
            conn.Open();
            var cmd = new MySqlCommand("DELETE FROM teams WHERE id=@id", conn);
            cmd.Parameters.AddWithValue("@id", id);
            cmd.ExecuteNonQuery();
        }

        private static Team MapTeam(MySqlDataReader r) => new()
        {
            Id = r.GetInt32("id"),
            Name = r.GetString("name"),
            LogoUrl = r.IsDBNull(r.GetOrdinal("logo_url")) ? "" : r.GetString("logo_url"),
            Country = r.IsDBNull(r.GetOrdinal("country")) ? "" : r.GetString("country"),
            CreatedAt = r.IsDBNull(r.GetOrdinal("created_at"))
                ? DateTime.MinValue : r.GetDateTime("created_at")
        };

        // ── PLAYERS ──────────────────────────────────────────────────────────────

        public List<Player> GetAllPlayers()
        {
            var list = new List<Player>();
            using var conn = GetConnection();
            conn.Open();
            using var r = new MySqlCommand(
                @"SELECT p.*, t.name AS team_name
                  FROM players p LEFT JOIN teams t ON p.team_id=t.id
                  ORDER BY p.username", conn).ExecuteReader();
            while (r.Read()) list.Add(MapPlayer(r));
            return list;
        }

        public void AddPlayer(Player p)
        {
            using var conn = GetConnection();
            conn.Open();
            var cmd = new MySqlCommand(
                @"INSERT INTO players (username, real_name, country, team_id, role, steam_profile)
                  VALUES(@u, @r, @c, @t, @ro, @s)", conn);
            cmd.Parameters.AddWithValue("@u", p.Username);
            cmd.Parameters.AddWithValue("@r", p.RealName);
            cmd.Parameters.AddWithValue("@c", p.Country);
            cmd.Parameters.AddWithValue("@t", (object?)p.TeamId ?? DBNull.Value);
            cmd.Parameters.AddWithValue("@ro", p.Role);
            cmd.Parameters.AddWithValue("@s", p.SteamProfile);
            cmd.ExecuteNonQuery();
        }

        public void UpdatePlayer(Player p)
        {
            using var conn = GetConnection();
            conn.Open();
            var cmd = new MySqlCommand(
                @"UPDATE players SET username=@u, real_name=@r, country=@c,
                  team_id=@t, role=@ro, steam_profile=@s WHERE id=@id", conn);
            cmd.Parameters.AddWithValue("@u", p.Username);
            cmd.Parameters.AddWithValue("@r", p.RealName);
            cmd.Parameters.AddWithValue("@c", p.Country);
            cmd.Parameters.AddWithValue("@t", (object?)p.TeamId ?? DBNull.Value);
            cmd.Parameters.AddWithValue("@ro", p.Role);
            cmd.Parameters.AddWithValue("@s", p.SteamProfile);
            cmd.Parameters.AddWithValue("@id", p.Id);
            cmd.ExecuteNonQuery();
        }

        public void DeletePlayer(int id)
        {
            using var conn = GetConnection();
            conn.Open();
            var cmd = new MySqlCommand("DELETE FROM players WHERE id=@id", conn);
            cmd.Parameters.AddWithValue("@id", id);
            cmd.ExecuteNonQuery();
        }

        private static Player MapPlayer(MySqlDataReader r) => new()
        {
            Id = r.GetInt32("id"),
            Username = r.GetString("username"),
            RealName = r.IsDBNull(r.GetOrdinal("real_name")) ? "" : r.GetString("real_name"),
            Country = r.IsDBNull(r.GetOrdinal("country")) ? "" : r.GetString("country"),
            TeamId = r.IsDBNull(r.GetOrdinal("team_id")) ? null : r.GetInt32("team_id"),
            TeamName = r.IsDBNull(r.GetOrdinal("team_name")) ? "" : r.GetString("team_name"),
            Role = r.IsDBNull(r.GetOrdinal("role")) ? "" : r.GetString("role"),
            SteamProfile = r.IsDBNull(r.GetOrdinal("steam_profile")) ? "" : r.GetString("steam_profile")
        };

        // ── CASTERS ──────────────────────────────────────────────────────────────

        public List<Caster> GetAllCasters()
        {
            var list = new List<Caster>();
            using var conn = GetConnection();
            conn.Open();
            using var r = new MySqlCommand(
                "SELECT * FROM casters ORDER BY name", conn).ExecuteReader();
            while (r.Read())
            {
                list.Add(new Caster
                {
                    Id = r.GetInt32("id"),
                    Name = r.GetString("name"),
                    Language = r.IsDBNull(r.GetOrdinal("language")) ? "" : r.GetString("language"),
                    ChannelUrl = r.IsDBNull(r.GetOrdinal("channel_url")) ? "" : r.GetString("channel_url")
                });
            }
            return list;
        }

        public void AddCaster(Caster c)
        {
            using var conn = GetConnection();
            conn.Open();
            var cmd = new MySqlCommand(
                "INSERT INTO casters (name, language, channel_url) VALUES(@n, @l, @u)", conn);
            cmd.Parameters.AddWithValue("@n", c.Name);
            cmd.Parameters.AddWithValue("@l", c.Language);
            cmd.Parameters.AddWithValue("@u", c.ChannelUrl);
            cmd.ExecuteNonQuery();
        }

        public void UpdateCaster(Caster c)
        {
            using var conn = GetConnection();
            conn.Open();
            var cmd = new MySqlCommand(
                "UPDATE casters SET name=@n, language=@l, channel_url=@u WHERE id=@id", conn);
            cmd.Parameters.AddWithValue("@n", c.Name);
            cmd.Parameters.AddWithValue("@l", c.Language);
            cmd.Parameters.AddWithValue("@u", c.ChannelUrl);
            cmd.Parameters.AddWithValue("@id", c.Id);
            cmd.ExecuteNonQuery();
        }

        public void DeleteCaster(int id)
        {
            using var conn = GetConnection();
            conn.Open();
            var cmd = new MySqlCommand("DELETE FROM casters WHERE id=@id", conn);
            cmd.Parameters.AddWithValue("@id", id);
            cmd.ExecuteNonQuery();
        }

        // ── MATCHES ──────────────────────────────────────────────────────────────

        public List<Match> GetMatchesByPeriod(int months)
        {
            var list = new List<Match>();
            using var conn = GetConnection();
            conn.Open();
            var cmd = new MySqlCommand(
                @"SELECT m.*, t1.name AS team1_name, t2.name AS team2_name,
                         c.name AS caster_name
                  FROM matches m
                  JOIN teams t1 ON m.team1_id=t1.id
                  JOIN teams t2 ON m.team2_id=t2.id
                  LEFT JOIN casters c ON m.caster_id=c.id
                  WHERE m.match_date >= DATE_SUB(NOW(), INTERVAL @mo MONTH)
                  ORDER BY m.match_date DESC", conn);
            cmd.Parameters.AddWithValue("@mo", months);
            using var r = cmd.ExecuteReader();
            while (r.Read()) list.Add(MapMatch(r));
            return list;
        }

        public void AddMatch(Match m)
        {
            using var conn = GetConnection();
            conn.Open();
            var cmd = new MySqlCommand(
                @"INSERT INTO matches
                  (team1_id, team2_id, score_team1, score_team2, match_date, map, tournament, video_url, caster_id)
                  VALUES(@t1, @t2, @s1, @s2, @d, @mp, @to, @v, @c)", conn);
            cmd.Parameters.AddWithValue("@t1", m.Team1Id);
            cmd.Parameters.AddWithValue("@t2", m.Team2Id);
            cmd.Parameters.AddWithValue("@s1", m.ScoreTeam1);
            cmd.Parameters.AddWithValue("@s2", m.ScoreTeam2);
            cmd.Parameters.AddWithValue("@d", m.MatchDate);
            cmd.Parameters.AddWithValue("@mp", m.Map);
            cmd.Parameters.AddWithValue("@to", m.Tournament);
            cmd.Parameters.AddWithValue("@v", m.VideoUrl);
            cmd.Parameters.AddWithValue("@c", (object?)m.CasterId ?? DBNull.Value);
            cmd.ExecuteNonQuery();
        }

        public void UpdateMatch(Match m)
        {
            using var conn = GetConnection();
            conn.Open();
            var cmd = new MySqlCommand(
                @"UPDATE matches SET team1_id=@t1, team2_id=@t2, score_team1=@s1,
                  score_team2=@s2, match_date=@d, map=@mp, tournament=@to,
                  video_url=@v, caster_id=@c WHERE id=@id", conn);
            cmd.Parameters.AddWithValue("@t1", m.Team1Id);
            cmd.Parameters.AddWithValue("@t2", m.Team2Id);
            cmd.Parameters.AddWithValue("@s1", m.ScoreTeam1);
            cmd.Parameters.AddWithValue("@s2", m.ScoreTeam2);
            cmd.Parameters.AddWithValue("@d", m.MatchDate);
            cmd.Parameters.AddWithValue("@mp", m.Map);
            cmd.Parameters.AddWithValue("@to", m.Tournament);
            cmd.Parameters.AddWithValue("@v", m.VideoUrl);
            cmd.Parameters.AddWithValue("@c", (object?)m.CasterId ?? DBNull.Value);
            cmd.Parameters.AddWithValue("@id", m.Id);
            cmd.ExecuteNonQuery();
        }

        public void DeleteMatch(int id)
        {
            using var conn = GetConnection();
            conn.Open();
            var cmd = new MySqlCommand("DELETE FROM matches WHERE id=@id", conn);
            cmd.Parameters.AddWithValue("@id", id);
            cmd.ExecuteNonQuery();
        }

        private static Match MapMatch(MySqlDataReader r) => new()
        {
            Id = r.GetInt32("id"),
            Team1Id = r.GetInt32("team1_id"),
            Team2Id = r.GetInt32("team2_id"),
            Team1Name = r.GetString("team1_name"),
            Team2Name = r.GetString("team2_name"),
            ScoreTeam1 = r.GetInt32("score_team1"),
            ScoreTeam2 = r.GetInt32("score_team2"),
            MatchDate = r.GetDateTime("match_date"),
            Map = r.IsDBNull(r.GetOrdinal("map")) ? "" : r.GetString("map"),
            Tournament = r.IsDBNull(r.GetOrdinal("tournament")) ? "" : r.GetString("tournament"),
            VideoUrl = r.IsDBNull(r.GetOrdinal("video_url")) ? "" : r.GetString("video_url"),
            CasterId = r.IsDBNull(r.GetOrdinal("caster_id")) ? null : r.GetInt32("caster_id"),
            CasterName = r.IsDBNull(r.GetOrdinal("caster_name")) ? "" : r.GetString("caster_name")
        };

        // ── MATCH PLAYERS ────────────────────────────────────────────────────────

        public List<MatchPlayer> GetMatchPlayers(int matchId)
        {
            var list = new List<MatchPlayer>();
            using var conn = GetConnection();
            conn.Open();
            var cmd = new MySqlCommand(
                @"SELECT mp.*, p.username AS player_username, t.name AS team_name
                  FROM match_players mp
                  JOIN players p ON mp.player_id=p.id
                  JOIN teams t ON mp.team_id=t.id
                  WHERE mp.match_id=@mid", conn);
            cmd.Parameters.AddWithValue("@mid", matchId);
            using var r = cmd.ExecuteReader();
            while (r.Read())
            {
                list.Add(new MatchPlayer
                {
                    Id = r.GetInt32("id"),
                    MatchId = r.GetInt32("match_id"),
                    PlayerId = r.GetInt32("player_id"),
                    TeamId = r.GetInt32("team_id"),
                    PlayerUsername = r.GetString("player_username"),
                    TeamName = r.GetString("team_name"),
                    Kills = r.GetInt32("kills"),
                    Deaths = r.GetInt32("deaths"),
                    Assists = r.GetInt32("assists")
                });
            }
            return list;
        }

        // ── COMMENTS ─────────────────────────────────────────────────────────────

        public List<Comment> GetComments(int matchId)
        {
            var list = new List<Comment>();
            using var conn = GetConnection();
            conn.Open();
            var cmd = new MySqlCommand(
                "SELECT * FROM comments WHERE match_id=@mid ORDER BY created_at DESC", conn);
            cmd.Parameters.AddWithValue("@mid", matchId);
            using var r = cmd.ExecuteReader();
            while (r.Read())
            {
                list.Add(new Comment
                {
                    Id = r.GetInt32("id"),
                    MatchId = r.GetInt32("match_id"),
                    AuthorName = r.GetString("author_name"),
                    Content = r.GetString("content"),
                    CreatedAt = r.GetDateTime("created_at")
                });
            }
            return list;
        }

        public void AddComment(Comment c)
        {
            using var conn = GetConnection();
            conn.Open();
            var cmd = new MySqlCommand(
                "INSERT INTO comments (match_id,author_name,content) VALUES(@mid,@a,@co)", conn);
            cmd.Parameters.AddWithValue("@mid", c.MatchId);
            cmd.Parameters.AddWithValue("@a", c.AuthorName);
            cmd.Parameters.AddWithValue("@co", c.Content);
            cmd.ExecuteNonQuery();
        }

        public void UpdateComment(Comment c)
        {
            using var conn = GetConnection();
            conn.Open();
            var cmd = new MySqlCommand(
                "UPDATE comments SET author_name=@a,content=@co WHERE id=@id", conn);
            cmd.Parameters.AddWithValue("@a", c.AuthorName);
            cmd.Parameters.AddWithValue("@co", c.Content);
            cmd.Parameters.AddWithValue("@id", c.Id);
            cmd.ExecuteNonQuery();
        }

        public void DeleteComment(int id)
        {
            using var conn = GetConnection();
            conn.Open();
            var cmd = new MySqlCommand("DELETE FROM comments WHERE id=@id", conn);
            cmd.Parameters.AddWithValue("@id", id);
            cmd.ExecuteNonQuery();
        }
    }
}