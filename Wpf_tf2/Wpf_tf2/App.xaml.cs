using System.Windows;

namespace tf2_database
{
    public partial class App : Application
    {
        private static bool _isDark = true;
        public static bool IsDark => _isDark;

        public static void ToggleTheme()
        {
            _isDark = !_isDark;
            var uri = new Uri(
                _isDark ? "Styles/DarkTheme.xaml" : "Styles/LightTheme.xaml",
                UriKind.Relative);
            Current.Resources.MergedDictionaries.Clear();
            Current.Resources.MergedDictionaries.Add(new ResourceDictionary { Source = uri });

            // Re-register converters after clearing
            var helpers = typeof(Helpers.BoolToVisibilityConverter).Namespace;
            Current.Resources["BoolToVisibility"]        = new Helpers.BoolToVisibilityConverter();
            Current.Resources["InverseBoolToVisibility"] = new Helpers.InverseBoolToVisibilityConverter();
        }
    }
}
