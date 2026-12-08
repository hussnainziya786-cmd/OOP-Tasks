using System;
using System.Windows.Forms;
using BasketballDesktopApp.Forms;

namespace BasketballDesktopApp
{
    internal static class Program
    {
        [STAThread]
        static void Main()
        {
            ApplicationConfiguration.Initialize();

            // Flow: Login -> Main window. If the user presses Logout, show Login again.
            while (true)
            {
                using (LoginForm login = new LoginForm())
                {
                    if (login.ShowDialog() != DialogResult.OK)
                        break;                      // closed login or too many wrong attempts
                }

                MainForm main = new MainForm();
                Application.Run(main);
                bool loggedOut = main.LoggedOut;
                main.Dispose();

                if (!loggedOut)
                    break;                          // user closed the window with X
            }
        }
    }
}
