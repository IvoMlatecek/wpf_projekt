using System.Collections.ObjectModel;
using System.Windows;
using System.Windows.Input;
using tf2_database.Data;
using tf2_database.Helpers;
using tf2_database.Models;

namespace tf2_database.ViewModels
{
    public class CastersViewModel : BaseViewModel
    {
        private readonly DatabaseService _db;
        public ObservableCollection<Caster> Casters { get; } = new();

        private Caster? _selected;
        public Caster? SelectedCaster
        {
            get => _selected;
            set { SetField(ref _selected, value); OnPropertyChanged(nameof(IsSelected)); }
        }

        private string _name = ""; public string Name { get => _name; set => SetField(ref _name, value); }
        private string _lang = ""; public string Language { get => _lang; set => SetField(ref _lang, value); }
        private string _url = ""; public string ChannelUrl { get => _url; set => SetField(ref _url, value); }

        public bool IsAdmin => SessionManager.IsAdmin;
        public bool IsSelected => SelectedCaster != null;

        public ICommand AddCommand { get; }
        public ICommand SaveCommand { get; }
        public ICommand DeleteCommand { get; }
        public ICommand SelectCommand { get; }

        public CastersViewModel(DatabaseService db)
        {
            _db = db;
            AddCommand    = new RelayCommand(Add,    () => IsAdmin && !string.IsNullOrWhiteSpace(Name));
            SaveCommand   = new RelayCommand(Save,   () => IsAdmin && SelectedCaster != null);
            DeleteCommand = new RelayCommand(Delete, () => IsAdmin && SelectedCaster != null);
            SelectCommand = new RelayCommand<Caster>(c => { SelectedCaster = c; Populate(); });
            Load();
        }

        public void Load()
        {
            Casters.Clear();
            foreach (var c in _db.GetAllCasters()) Casters.Add(c);
        }

        private void Add()
        {
            _db.AddCaster(new Caster { Name = Name, Language = Language, ChannelUrl = ChannelUrl });
            Clear(); Load();
        }

        private void Save()
        {
            if (SelectedCaster == null) return;
            SelectedCaster.Name = Name; SelectedCaster.Language = Language; SelectedCaster.ChannelUrl = ChannelUrl;
            _db.UpdateCaster(SelectedCaster);
            Load(); MessageBox.Show("Caster saved.", "Success");
        }

        private void Delete()
        {
            if (SelectedCaster == null) return;
            if (MessageBox.Show($"Delete {SelectedCaster.Name}?", "Confirm",
                MessageBoxButton.YesNo) == MessageBoxResult.Yes)
            { _db.DeleteCaster(SelectedCaster.Id); SelectedCaster = null; Clear(); Load(); }
        }

        private void Populate()
        {
            if (SelectedCaster == null) return;
            Name = SelectedCaster.Name; Language = SelectedCaster.Language; ChannelUrl = SelectedCaster.ChannelUrl;
        }

        private void Clear() { Name = ""; Language = ""; ChannelUrl = ""; }
    }
}
