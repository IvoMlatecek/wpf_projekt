using System.Collections.ObjectModel;
using System.Windows;
using System.Windows.Input;
using tf2_database.Data;
using tf2_database.Helpers;
using tf2_database.Models;

namespace tf2_database.ViewModels
{
    public class PlayersViewModel : BaseViewModel
    {
        private readonly DatabaseService _db;
        public ObservableCollection<Player> Players { get; } = new();
        public ObservableCollection<Team> Teams { get; } = new();

        private Player? _selected;
        public Player? SelectedPlayer
        {
            get => _selected;
            set { SetField(ref _selected, value); OnPropertyChanged(nameof(IsSelected)); }
        }

        private string _username = ""; public string Username { get => _username; set => SetField(ref _username, value); }
        private string _realName = ""; public string RealName { get => _realName; set => SetField(ref _realName, value); }
        private string _country = ""; public string Country { get => _country; set => SetField(ref _country, value); }
        private string _role = ""; public string Role { get => _role; set => SetField(ref _role, value); }
        private string _steam = ""; public string SteamProfile { get => _steam; set => SetField(ref _steam, value); }
        private Team? _team; public Team? SelectedTeam { get => _team; set => SetField(ref _team, value); }

        public bool IsAdmin => SessionManager.IsAdmin;
        public bool IsSelected => SelectedPlayer != null;

        public ICommand AddCommand { get; }
        public ICommand SaveCommand { get; }
        public ICommand DeleteCommand { get; }
        public ICommand SelectCommand { get; }

        public PlayersViewModel(DatabaseService db)
        {
            _db = db;
            AddCommand    = new RelayCommand(Add,    () => IsAdmin && !string.IsNullOrWhiteSpace(Username));
            SaveCommand   = new RelayCommand(Save,   () => IsAdmin && SelectedPlayer != null);
            DeleteCommand = new RelayCommand(Delete, () => IsAdmin && SelectedPlayer != null);
            SelectCommand = new RelayCommand<Player>(p => { SelectedPlayer = p; Populate(); });
            Load();
        }

        public void Load()
        {
            Players.Clear();
            foreach (var p in _db.GetAllPlayers()) Players.Add(p);
            Teams.Clear();
            foreach (var t in _db.GetAllTeams()) Teams.Add(t);
        }

        private void Add()
        {
            _db.AddPlayer(new Player
            {
                Username = Username, RealName = RealName, Country = Country,
                Role = Role, SteamProfile = SteamProfile, TeamId = SelectedTeam?.Id
            });
            Clear(); Load();
        }

        private void Save()
        {
            if (SelectedPlayer == null) return;
            SelectedPlayer.Username = Username; SelectedPlayer.RealName = RealName;
            SelectedPlayer.Country = Country; SelectedPlayer.Role = Role;
            SelectedPlayer.SteamProfile = SteamProfile; SelectedPlayer.TeamId = SelectedTeam?.Id;
            _db.UpdatePlayer(SelectedPlayer);
            Load(); MessageBox.Show("Player saved.", "Success");
        }

        private void Delete()
        {
            if (SelectedPlayer == null) return;
            if (MessageBox.Show($"Delete {SelectedPlayer.Username}?", "Confirm",
                MessageBoxButton.YesNo) == MessageBoxResult.Yes)
            { _db.DeletePlayer(SelectedPlayer.Id); SelectedPlayer = null; Clear(); Load(); }
        }

        private void Populate()
        {
            if (SelectedPlayer == null) return;
            Username = SelectedPlayer.Username; RealName = SelectedPlayer.RealName;
            Country = SelectedPlayer.Country; Role = SelectedPlayer.Role;
            SteamProfile = SelectedPlayer.SteamProfile;
            SelectedTeam = Teams.FirstOrDefault(t => t.Id == SelectedPlayer.TeamId);
        }

        private void Clear()
        {
            Username = ""; RealName = ""; Country = ""; Role = ""; SteamProfile = ""; SelectedTeam = null;
        }
    }
}
