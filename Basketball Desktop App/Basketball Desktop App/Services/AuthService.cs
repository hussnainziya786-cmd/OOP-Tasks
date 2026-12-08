using System;

namespace BasketballDesktopApp.Services
{
    // ENCAPSULATION: the admin username and password are private constants.
    // Other classes can only call Login() - they can never read the password.
    public class AuthService
    {
        private const string AdminUsername = "admin";
        private const string AdminPassword = "admin123";     // change the password here

        public bool Login(string username, string password)
        {
            if (username == null || password == null)
                return false;

            bool userOk = string.Equals(username.Trim(), AdminUsername, StringComparison.OrdinalIgnoreCase);
            bool passOk = password == AdminPassword;
            return userOk && passOk;
        }
    }
}
