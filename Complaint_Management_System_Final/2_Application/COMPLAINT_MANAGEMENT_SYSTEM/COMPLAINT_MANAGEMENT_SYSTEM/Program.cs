using Complaint_Management_System;

namespace COMPLAINT_MANAGEMENT_SYSTEM
{
    internal static class Program
    {
        /// <summary>
        ///  The main entry point for the application.
        /// </summary>
        [STAThread]
        static void Main()
        {
            // Safety net: any error that a form did not catch is shown as a message
            // instead of the program crashing. (Must be set before any window is created.)
            Application.SetUnhandledExceptionMode(UnhandledExceptionMode.CatchException);

            Application.ThreadException += (sender, e) =>
                MessageBox.Show("An unexpected error occurred:\n\n" + e.Exception.Message,
                    "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);

            AppDomain.CurrentDomain.UnhandledException += (sender, e) =>
                MessageBox.Show("An unexpected error occurred:\n\n" +
                    ((e.ExceptionObject as Exception)?.Message ?? "Unknown error"),
                    "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);

            // To customize application configuration such as set high DPI settings or default font,
            // see https://aka.ms/applicationconfiguration.
            ApplicationConfiguration.Initialize();

            // Check the database once at start-up, with a clear message,
            // instead of a confusing SQL error on the first button press.
            if (!DBConnection.TestConnection())
            {
                MessageBox.Show(
                    "Cannot connect to the database \"Complaint_Management_System\".\n\n" +
                    "Make sure SQL Server is running, TABLES.sql and the procedures script " +
                    "have been run, and the server name in DBConnection.cs is correct.",
                    "Database Connection Failed",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            Application.Run(new LoginForm());
        }
    }
}
