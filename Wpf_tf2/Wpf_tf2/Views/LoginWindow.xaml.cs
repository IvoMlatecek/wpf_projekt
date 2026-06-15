using System.Windows;
using tf2_database.Data;
using tf2_database.Helpers;

namespace tf2_database.Views
{
    public partial class LoginWindow : Window
    {
        private readonly DatabaseService _db = new();

        public LoginWindow() => InitializeComponent();

        private void Login_Click(object sender, RoutedEventArgs e)
        {
            var user = UsernameBox.Text.Trim();
            var pass = PasswordBox.Password;

            if (string.IsNullOrEmpty(user) || string.IsNullOrEmpty(pass))
            {
                ErrorLabel.Text = "Enter username and password.";
                ErrorLabel.Visibility = Visibility.Visible;
                return;
            }

            if (_db.ValidateAdmin(user, pass))
            {
                SessionManager.Login();
                DialogResult = true;
                Close();
            }
            else
            {
                ErrorLabel.Text = "Invalid credentials.";
                ErrorLabel.Visibility = Visibility.Visible;
                PasswordBox.Clear();
            }
        }
    }
}
