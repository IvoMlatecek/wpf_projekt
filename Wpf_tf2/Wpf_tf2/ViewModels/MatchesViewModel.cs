using System.Collections.ObjectModel;
using System.Windows;
using System.Windows.Input;
using tf2_database.Data;
using tf2_database.Helpers;
using tf2_database.Models;

namespace tf2_database.ViewModels
{
    public class MatchesViewModel : BaseViewModel
    {
        private readonly DatabaseService _db;
        public ObservableCollection<Match> Matches { get; } = new();
        public ObservableCollection<Team> Teams { get; } = new();
        public ObservableCollection<Caster> Casters { get; } = new();
        public List<int> MonthOptions { get; } = new() { 1, 3, 6, 12, 24, 36 };

        private int _filterMonths = 12;
        public int FilterMonths
        {
            get => _filterMonths;
            set { SetField(ref _filterMonths, value); Load(); }
        }

        private Match? _selected;
        public Match? SelectedMatch
        {
            get => _selected;
            set { SetField(ref _selected, value); OnPropertyChanged(nameof(IsSelected)); }
        }

        private Team? _team1; public Team? Team1 { get => _team1; set => SetField(ref _team1, value); }
        private Team? _team2; public Team? Team2 { get => _team2; set => SetField(ref _team2, value); }
        private int _s1; public int Score1 { get => _s1; set => SetField(ref _s1, value); }
        private int _s2; public int Score2 { get => _s2; set => SetField(ref _s2, value); }
        private DateTime _date = DateTime.Today;
        public DateTime MatchDate { get => _date; set => SetField(ref _date, value); }
        private string _map = ""; public string Map { get => _map; set => SetField(ref _map, value); }
        private string _tourn = ""; public string Tournament { get => _tourn; set => SetField(ref _tourn, value); }
        private string _video = ""; public string VideoUrl { get => _video; set => SetField(ref _video, value); }
        private Caster? _caster; public Caster? Caster { get => _caster; set => SetField(ref _caster, value); }

        public bool IsAdmin => SessionManager.IsAdmin;
        public bool IsSelected => SelectedMatch != null;

        public ICommand AddCommand { get; }
        public ICommand SaveCommand { get; }
        public ICommand DeleteCommand { get; }
        public ICommand SelectCommand { get; }
        public ICommand OpenDetailCommand { get; }

        public event Action<Match>? OpenDetailRequested;

        public MatchesViewModel(DatabaseService db)
        {
            _db = db;
            AddCommand       = new RelayCommand(Add,    () => IsAdmin && Team1 != null && Team2 != null);
            SaveCommand      = new RelayCommand(Save,   () => IsAdmin && SelectedMatch != null);
            DeleteCommand    = new RelayCommand(Delete, () => IsAdmin && SelectedMatch != null);
            SelectCommand    = new RelayCommand<Match>(m => { SelectedMatch = m; Populate(); });
            OpenDetailCommand = new RelayCommand<Match>(m => { if (m != null) OpenDetailRequested?.Invoke(m); });
            Load();
        }

        public void Load()
        {
            Matches.Clear();
            foreach (var m in _db.GetMatchesByPeriod(FilterMonths)) Matches.Add(m);
            Teams.Clear();
            foreach (var t in _db.GetAllTeams()) Teams.Add(t);
            Casters.Clear();
            foreach (var c in _db.GetAllCasters()) Casters.Add(c);
        }

        private void Add()
        {
            if (Team1 == null || Team2 == null) return;
            _db.AddMatch(new Match
            {
                Team1Id = Team1.Id, Team2Id = Team2.Id,
                ScoreTeam1 = Score1, ScoreTeam2 = Score2,
                MatchDate = MatchDate, Map = Map,
                Tournament = Tournament, VideoUrl = VideoUrl,
                CasterId = Caster?.Id
            });
            Clear(); Load();
        }

        private void Save()
        {
            if (SelectedMatch == null || Team1 == null || Team2 == null) return;
            SelectedMatch.Team1Id = Team1.Id; SelectedMatch.Team2Id = Team2.Id;
            SelectedMatch.ScoreTeam1 = Score1; SelectedMatch.ScoreTeam2 = Score2;
            SelectedMatch.MatchDate = MatchDate; SelectedMatch.Map = Map;
            SelectedMatch.Tournament = Tournament; SelectedMatch.VideoUrl = VideoUrl;
            SelectedMatch.CasterId = Caster?.Id;
            _db.UpdateMatch(SelectedMatch);
            Load(); MessageBox.Show("Match saved.", "Success");
        }

        private void Delete()
        {
            if (SelectedMatch == null) return;
            if (MessageBox.Show("Delete this match?", "Confirm",
                MessageBoxButton.YesNo) == MessageBoxResult.Yes)
            { _db.DeleteMatch(SelectedMatch.Id); SelectedMatch = null; Clear(); Load(); }
        }

        private void Populate()
        {
            if (SelectedMatch == null) return;
            Team1 = Teams.FirstOrDefault(t => t.Id == SelectedMatch.Team1Id);
            Team2 = Teams.FirstOrDefault(t => t.Id == SelectedMatch.Team2Id);
            Score1 = SelectedMatch.ScoreTeam1; Score2 = SelectedMatch.ScoreTeam2;
            MatchDate = SelectedMatch.MatchDate; Map = SelectedMatch.Map;
            Tournament = SelectedMatch.Tournament; VideoUrl = SelectedMatch.VideoUrl;
            Caster = Casters.FirstOrDefault(c => c.Id == SelectedMatch.CasterId);
        }

        private void Clear()
        {
            Team1 = null; Team2 = null; Score1 = 0; Score2 = 0;
            MatchDate = DateTime.Today; Map = ""; Tournament = ""; VideoUrl = ""; Caster = null;
        }
    }
}
