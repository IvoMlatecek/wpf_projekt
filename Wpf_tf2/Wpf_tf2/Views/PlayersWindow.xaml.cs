using System.Windows;
using tf2_database.Data;
using tf2_database.ViewModels;

namespace tf2_database.Views
{
    public partial class PlayersWindow : Window
    {
        public PlayersWindow(DatabaseService db)
        {
            InitializeComponent();
            DataContext = new PlayersViewModel(db);
        }
    }
}
