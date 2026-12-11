using System;
using System.Windows.Forms;

namespace StudentAssessmentSystem
{
    static class Program
    {
        [STAThread]
        static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);

            // Show the login, open the main window, and come back to login after logout.
            while (true)
            {
                using (var login = new LoginForm())
                {
                    if (login.ShowDialog() != DialogResult.OK) break;

                    var main = new MainForm(login.Role, login.UserName);
                    Application.Run(main);
                    if (!main.LoggedOut) break;
                }
            }
        }
    }
}
