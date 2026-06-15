using System.Windows;
using tf2_database.Data;
using tf2_database.Models;
using tf2_database.ViewModels;

namespace tf2_database.Views
{
    public partial class MatchDetailWindow : Window
    {
        public MatchDetailWindow(DatabaseService db, Match match)
        {
            InitializeComponent();
            var vm = new MatchDetailViewModel(db, match);
            DataContext = vm;

            if (!string.IsNullOrEmpty(vm.EmbedUrl))
                VideoBrowser.Navigate(vm.EmbedUrl);
        }
    }
}
