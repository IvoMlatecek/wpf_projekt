namespace tf2_database.Helpers
{
    public static class SessionManager
    {
        public static bool IsAdmin { get; private set; } = false;
        public static void Login() => IsAdmin = true;
        public static void Logout() => IsAdmin = false;
    }
}
