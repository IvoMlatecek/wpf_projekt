using System.Windows;
using tf2_database.Data;
using tf2_database.Helpers;

namespace tf2_database.Views
{
    public partial class HomeWindow : Window
    {
        private readonly DatabaseService _db = new();

        public HomeWindow()
        {
            InitializeComponent();
            RefreshAdminUI();
        }

        private void RefreshAdminUI()
        {
            AdminBadge.Visibility = SessionManager.IsAdmin ? Visibility.Visible : Visibility.Collapsed;
            LoginBtn.Content = SessionManager.IsAdmin ? "🔓  LOGOUT" : "🔒  ADMIN LOGIN";
        }

        private void ThemeBtn_Click(object sender, RoutedEventArgs e)
        {
            App.ToggleTheme();
            ThemeBtn.Content = App.IsDark ? "☀ Light" : "🌙 Dark";
        }

        private void Matches_Click(object sender, RoutedEventArgs e) => new MatchesWindow(_db).Show();
        private void Teams_Click(object sender, RoutedEventArgs e)   => new TeamsWindow(_db).Show();
        private void Players_Click(object sender, RoutedEventArgs e) => new PlayersWindow(_db).Show();
        private void Casters_Click(object sender, RoutedEventArgs e) => new CastersWindow(_db).Show();

        private void Login_Click(object sender, RoutedEventArgs e)
        {
            if (SessionManager.IsAdmin)
            {
                SessionManager.Logout();
                RefreshAdminUI();
                return;
            }
            var win = new LoginWindow { Owner = this };
            if (win.ShowDialog() == true)
                RefreshAdminUI();
        }
    }
}
