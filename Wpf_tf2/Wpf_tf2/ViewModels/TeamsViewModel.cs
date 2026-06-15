using System.Collections.ObjectModel;
using System.Windows;
using System.Windows.Input;
using tf2_database.Data;
using tf2_database.Helpers;
using tf2_database.Models;

namespace tf2_database.ViewModels
{
    public class TeamsViewModel : BaseViewModel
    {
        private readonly DatabaseService _db;
        public ObservableCollection<Team> Teams { get; } = new();

        private Team? _selected;
        public Team? SelectedTeam
        {
            get => _selected;
            set { SetField(ref _selected, value); OnPropertyChanged(nameof(IsSelected)); }
        }

        private string _name = "";
        public string Name { get => _name; set => SetField(ref _name, value); }
        private string _country = "";
        public string Country { get => _country; set => SetField(ref _country, value); }
        private string _logoUrl = "";
        public string LogoUrl { get => _logoUrl; set => SetField(ref _logoUrl, value); }

        public bool IsAdmin => SessionManager.IsAdmin;
        public bool IsSelected => SelectedTeam != null;

        public ICommand AddCommand { get; }
        public ICommand SaveCommand { get; }
        public ICommand DeleteCommand { get; }
        public ICommand SelectCommand { get; }

        public TeamsViewModel(DatabaseService db)
        {
            _db = db;
            AddCommand    = new RelayCommand(Add,    () => IsAdmin && !string.IsNullOrWhiteSpace(Name));
            SaveCommand   = new RelayCommand(Save,   () => IsAdmin && SelectedTeam != null);
            DeleteCommand = new RelayCommand(Delete, () => IsAdmin && SelectedTeam != null);
            SelectCommand = new RelayCommand<Team>(t => { SelectedTeam = t; Populate(); });
            Load();
        }

        public void Load()
        {
            Teams.Clear();
            foreach (var t in _db.GetAllTeams()) Teams.Add(t);
        }

        private void Add()
        {
            _db.AddTeam(new Team { Name = Name, Country = Country, LogoUrl = LogoUrl });
            Clear(); Load();
        }

        private void Save()
        {
            if (SelectedTeam == null) return;
            SelectedTeam.Name = Name; SelectedTeam.Country = Country; SelectedTeam.LogoUrl = LogoUrl;
            _db.UpdateTeam(SelectedTeam);
            Load(); MessageBox.Show("Team saved.", "Success");
        }

        private void Delete()
        {
            if (SelectedTeam == null) return;
            if (MessageBox.Show($"Delete {SelectedTeam.Name}?", "Confirm",
                MessageBoxButton.YesNo) == MessageBoxResult.Yes)
            { _db.DeleteTeam(SelectedTeam.Id); SelectedTeam = null; Clear(); Load(); }
        }

        private void Populate()
        {
            if (SelectedTeam == null) return;
            Name = SelectedTeam.Name; Country = SelectedTeam.Country; LogoUrl = SelectedTeam.LogoUrl;
        }

        private void Clear() { Name = ""; Country = ""; LogoUrl = ""; }
    }
}
