using System.Windows;
using tf2_database.Data;
using tf2_database.ViewModels;

namespace tf2_database.Views
{
    public partial class TeamsWindow : Window
    {
        public TeamsWindow(DatabaseService db)
        {
            InitializeComponent();
            DataContext = new TeamsViewModel(db);
        }
    }
}
