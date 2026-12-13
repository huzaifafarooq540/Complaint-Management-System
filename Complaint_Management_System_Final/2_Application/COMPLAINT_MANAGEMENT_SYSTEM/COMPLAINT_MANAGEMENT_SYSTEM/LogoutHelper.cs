using System;
using System.Drawing;
using System.Windows.Forms;

namespace COMPLAINT_MANAGEMENT_SYSTEM
{
    // Adds the same "Logout" button to the top-right corner of any form.
    //
    // How logout works:
    //   1. A management window (Users, Complaints, ...) closes itself with
    //      DialogResult = LogoutResult.
    //   2. DashboardForm sees that result, marks LoggedOut = true and closes.
    //   3. LoginForm sees dashboard.LoggedOut and shows itself again
    //      (instead of exiting the application).
    public static class LogoutHelper
    {
        // DialogResult that means "the user pressed Logout" (Abort is not used anywhere else).
        public const DialogResult LogoutResult = DialogResult.Abort;

        // For management windows opened with ShowDialog() from the Dashboard.
        public static void AddLogoutButton(Form form)
        {
            AddLogoutButton(form, () => form.DialogResult = LogoutResult);
        }

        // For the Dashboard (or any form that needs its own logout action).
        public static void AddLogoutButton(Form form, Action onLogout)
        {
            Button btnLogout = new Button
            {
                Name = "btnLogout",
                Text = "Logout",
                Size = new Size(110, 38),
                BackColor = Color.White,
                ForeColor = Color.DarkRed,
                Font = new Font("Segoe UI", 10, FontStyle.Bold),
                FlatStyle = FlatStyle.Flat,
                Cursor = Cursors.Hand,
                TabStop = false,
                Anchor = AnchorStyles.Top | AnchorStyles.Right
            };

            btnLogout.FlatAppearance.BorderColor = Color.DarkRed;

            btnLogout.Click += (sender, e) =>
            {
                DialogResult answer = MessageBox.Show(
                    "Are you sure you want to logout?",
                    "Logout",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Question);

                if (answer == DialogResult.Yes)
                    onLogout();
            };

            // Put the button in the blue header (pnlHeader) if the form has one,
            // otherwise directly on the form, next to the title.
            Control parent = form;
            int headerHeight = 80;

            Control[] headers = form.Controls.Find("pnlHeader", true);

            if (headers.Length == 0)
            {
                // Some forms name the header panel differently (e.g. panel1):
                // use whatever panel holds the title label.
                Control[] titles = form.Controls.Find("lblTitle", true);

                if (titles.Length > 0 && titles[0].Parent is Panel titlePanel)
                    headers = new Control[] { titlePanel };
            }

            if (headers.Length > 0)
            {
                parent = headers[0];
                headerHeight = parent.Height;
            }

            // The header panels are a few pixels wider than the window, so use
            // whichever is narrower to keep the button fully visible.
            int availableWidth = Math.Min(parent.ClientSize.Width, form.ClientSize.Width);

            btnLogout.Location = new Point(
                availableWidth - btnLogout.Width - 15,
                Math.Max(5, (headerHeight - btnLogout.Height) / 2));

            parent.Controls.Add(btnLogout);

            // The title label fills the whole header, so bring the button in front of it.
            btnLogout.BringToFront();
        }
    }
}
