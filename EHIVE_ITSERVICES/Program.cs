using ProductInventorySystem.Data;
using ProductInventorySystem.Forms;

namespace ProductInventorySystem;

static class Program
{
    [STAThread]
    static void Main()
    {
        ApplicationConfiguration.Initialize();

        // Global unhandled exception handler — shows a readable error instead of silent crash
        Application.ThreadException += (s, e) =>
        {
            MessageBox.Show(
                $"An unexpected error occurred:\n\n{e.Exception.Message}\n\n{e.Exception.StackTrace}",
                "EHIVE — Application Error",
                MessageBoxButtons.OK,
                MessageBoxIcon.Error);
        };
        AppDomain.CurrentDomain.UnhandledException += (s, e) =>
        {
            MessageBox.Show(
                $"A fatal error occurred:\n\n{(e.ExceptionObject as Exception)?.Message}",
                "EHIVE — Fatal Error",
                MessageBoxButtons.OK,
                MessageBoxIcon.Error);
        };

        while (true)
        {
            using var loginForm = new LoginForm();
            var result = loginForm.ShowDialog();

            if (result == DialogResult.OK && SessionManager.IsAuthenticated)
            {
                try
                {
                    using var mainForm = new MainForm();
                    Application.Run(mainForm);

                    // If user logged out (SessionManager.CurrentUser cleared), show login screen again
                    if (SessionManager.CurrentUser == null)
                    {
                        continue;
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show(
                        $"Failed to open the main window:\n\n{ex.Message}\n\nSource: {ex.Source}\n\n{ex.StackTrace}",
                        "EHIVE — Startup Error",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Error);
                    // Go back to login so user can retry or check DB settings
                    continue;
                }
                break;
            }
            else
            {
                // User closed the login dialog
                break;
            }
        }
    }    
}
