using System.Windows;
using tf2_database.Data;
using tf2_database.ViewModels;

namespace tf2_database.Views
{
    public partial class CastersWindow : Window
    {
        public CastersWindow(DatabaseService db)
        {
            InitializeComponent();
            DataContext = new CastersViewModel(db);
        }
    }
}
