// Application entry point: shows the login, then the main window, and repeats after a logout.

using PMS_v1.Forms;
using PMS_v1.ExceptionHandler;

namespace pms_UI
{
    internal static class Program
    {
        [STAThread]
        static void Main()
        {
            // Show a message for any unhandled error instead of closing the app
            ErrorHandler.Install();
            ApplicationConfiguration.Initialize();

            while (true)
            {
                var login = new Login();
                if (login.ShowDialog() != DialogResult.OK) break;

                var main = new Main();
                Application.Run(main);

                // Closed with X (not logged out): exit the app
                if (!main.LoggedOut) break;
            }


        }
    }
}