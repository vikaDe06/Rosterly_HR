using System;
using System.Windows.Forms;
using Microsoft.Data.SqlClient;
using Rosterly_HR.Data;

namespace Rosterly_HR
{
    internal static class Program
    {
        [STAThread]
        static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);

            try
            {
                DbSeeder.CreateDemoAccountsIfNeeded();
            }
            catch (SqlException ex)
            {
                MessageBox.Show(
                    "The RosterlyHR database is not ready. Run Database\\RosterlyHR.sql first.\n\n" + ex.Message,
                    "ROSTERLY", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            bool keepRunning = true;
            while (keepRunning)
            {
                LoginForm login = new LoginForm();
                if (login.ShowDialog() != DialogResult.OK)
                {
                    break;
                }

                MainForm main = new MainForm();
                DialogResult result = main.ShowDialog();
                if (result != DialogResult.Retry)
                {
                    break;
                }
            }
        }
    }
}