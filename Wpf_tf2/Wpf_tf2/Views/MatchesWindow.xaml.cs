using System.Windows;
using tf2_database.Data;
using tf2_database.ViewModels;

namespace tf2_database.Views
{
    public partial class MatchesWindow : Window
    {
        public MatchesWindow(DatabaseService db)
        {
            InitializeComponent();
            var vm = new MatchesViewModel(db);
            vm.OpenDetailRequested += match => new MatchDetailWindow(db, match).Show();
            DataContext = vm;
        }
    }
}
