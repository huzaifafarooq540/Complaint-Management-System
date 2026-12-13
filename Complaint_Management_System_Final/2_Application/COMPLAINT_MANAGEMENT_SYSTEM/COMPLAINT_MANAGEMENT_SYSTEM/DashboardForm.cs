
using System;
using System.Data;
using System.Windows.Forms;
using Microsoft.Data.SqlClient;
using Complaint_Management_System;

namespace COMPLAINT_MANAGEMENT_SYSTEM
{
    public partial class DashboardForm : Form
    {
        private readonly int userId;
        private readonly string userRole;
        private string? startupError = null;

        // True when the user pressed Logout (here or in any management window).
        // LoginForm checks this to show the login screen again instead of exiting.
        public bool LoggedOut { get; private set; }

        public DashboardForm(int userId, string userRole)
        {
            InitializeComponent();

            LogoutHelper.AddLogoutButton(this, LogOut);

            this.userId = userId;
            this.userRole = userRole.Trim().ToLower();

            // Errors are shown in the Load event: calling Close() inside the
            // constructor disposes the form before it is shown.
            Load += DashboardForm_Load;

            ConfigureDashboard();

            btnUsers.Click += btnUsers_Click;
            btnComplaints.Click += btnComplaints_Click;
            btnStaff.Click += btnStaff_Click;
            btnCategories.Click += btnCategories_Click;
            btnStatuses.Click += btnStatuses_Click;
            btnPriorities.Click += btnPriorities_Click;
            btnAssignments.Click += btnAssignments_Click;
            btnHistory.Click += btnHistory_Click;

            LoadDashboardCounts();
        }

        private void ConfigureDashboard()
        {
            if (userRole == "admin")
            {
                lblDashboardTitle.Text = "Admin Dashboard";
                ShowAdminControls();
            }
            else if (userRole == "customer")
            {
                lblDashboardTitle.Text = "Customer Dashboard";

                HideAllManagementControls();

                lblQuickAccess.Location = new System.Drawing.Point(30, 180);

                btnComplaints.Visible = true;
                btnHistory.Visible = true;

                btnComplaints.Location = new System.Drawing.Point(260, 260);
                btnHistory.Location = new System.Drawing.Point(520, 260);
            }
            else if (userRole == "staff")
            {
                lblDashboardTitle.Text = "Staff Dashboard";

                HideAllManagementControls();

                lblQuickAccess.Location = new System.Drawing.Point(30, 180);

                btnComplaints.Visible = true;
                btnAssignments.Visible = true;
                btnHistory.Visible = true;

                btnComplaints.Location = new System.Drawing.Point(30, 260);
                btnAssignments.Location = new System.Drawing.Point(270, 260);
                btnHistory.Location = new System.Drawing.Point(510, 260);
            }
            else
            {
                startupError = "Invalid user role.";
            }
        }

        private void DashboardForm_Load(object? sender, EventArgs e)
        {
            if (startupError != null)
            {
                MessageBox.Show(startupError);
                Close();
            }
        }

        // Opens a child window, then refreshes the dashboard counts when it closes
        // (so a new/resolved complaint is reflected immediately).
        private void OpenChildForm(Form childForm)
        {
            DialogResult result = DialogResult.None;

            using (childForm)
            {
                if (!childForm.IsDisposed)
                    result = childForm.ShowDialog(this);
            }

            // Logout was pressed inside the management window.
            if (result == LogoutHelper.LogoutResult)
            {
                LogOut();
                return;
            }

            LoadDashboardCounts();
        }

        private void LogOut()
        {
            LoggedOut = true;
            Close();
        }

        private void ShowAdminControls()
        {
            pnlTotal.Visible = true;
            pnlPending.Visible = true;
            pnlResolved.Visible = true;
            pnlStaff.Visible = true;

            lblQuickAccess.Location = new System.Drawing.Point(30, 320);

            btnUsers.Visible = true;
            btnComplaints.Visible = true;
            btnStaff.Visible = true;
            btnCategories.Visible = true;
            btnStatuses.Visible = true;
            btnPriorities.Visible = true;
            btnAssignments.Visible = true;
            btnHistory.Visible = true;
        }

        private void HideAllManagementControls()
        {
            pnlTotal.Visible = false;
            pnlPending.Visible = false;
            pnlResolved.Visible = false;
            pnlStaff.Visible = false;

            btnUsers.Visible = false;
            btnComplaints.Visible = false;
            btnStaff.Visible = false;
            btnCategories.Visible = false;
            btnStatuses.Visible = false;
            btnPriorities.Visible = false;
            btnAssignments.Visible = false;
            btnHistory.Visible = false;
        }

        private void LoadDashboardCounts()
        {
            if (userRole != "admin")
                return;

            try
            {
                using (SqlConnection con = DBConnection.GetConnection())
                {
                    con.Open();

                    string query = @"
                        SELECT COUNT(*)
                        FROM Complaints
                        WHERE is_active = 1";

                    using (SqlCommand cmd = new SqlCommand(query, con))
                    {
                        lblTotalCount.Text = cmd.ExecuteScalar().ToString();
                    }

                    query = @"
                        SELECT COUNT(*)
                        FROM Complaints c
                        INNER JOIN Statuses s
                            ON c.status_id = s.status_id
                        WHERE c.is_active = 1
                        AND s.status_name = 'Pending'";

                    using (SqlCommand cmd = new SqlCommand(query, con))
                    {
                        lblPendingCount.Text = cmd.ExecuteScalar().ToString();
                    }

                    query = @"
                        SELECT COUNT(*)
                        FROM Complaints c
                        INNER JOIN Statuses s
                            ON c.status_id = s.status_id
                        WHERE c.is_active = 1
                        AND s.status_name = 'Resolved'";

                    using (SqlCommand cmd = new SqlCommand(query, con))
                    {
                        lblResolvedCount.Text = cmd.ExecuteScalar().ToString();
                    }

                    query = @"
                        SELECT COUNT(*)
                        FROM Staff s
                        INNER JOIN Users u ON u.user_id = s.user_id
                        WHERE s.is_active = 1
                        AND u.is_active = 1";

                    using (SqlCommand cmd = new SqlCommand(query, con))
                    {
                        lblStaffCount.Text = cmd.ExecuteScalar().ToString();
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void btnUsers_Click(object? sender, EventArgs e)
        {
            if (userRole == "admin")
                OpenChildForm(new UsersForm(userId));
        }

        private void btnComplaints_Click(object? sender, EventArgs e)
        {
            OpenChildForm(new ComplaintsForm(userId, userRole));
        }

        private void btnStaff_Click(object? sender, EventArgs e)
        {
            if (userRole == "admin")
                OpenChildForm(new StaffForm());
        }

        private void btnCategories_Click(object? sender, EventArgs e)
        {
            if (userRole == "admin")
                OpenChildForm(new CategoriesForm());
        }

        private void btnStatuses_Click(object? sender, EventArgs e)
        {
            if (userRole == "admin")
                OpenChildForm(new StatusesForm());
        }

        private void btnPriorities_Click(object? sender, EventArgs e)
        {
            if (userRole == "admin")
                OpenChildForm(new PrioritiesForm());
        }

        private void btnAssignments_Click(object? sender, EventArgs e)
        {
            if (userRole == "admin" || userRole == "staff")
                OpenChildForm(new AssignmentsForm(userId, userRole));
        }

        private void btnHistory_Click(object? sender, EventArgs e)
        {
            OpenChildForm(new ComplaintHistoryForm(userId, userRole));
        }
    }
}
