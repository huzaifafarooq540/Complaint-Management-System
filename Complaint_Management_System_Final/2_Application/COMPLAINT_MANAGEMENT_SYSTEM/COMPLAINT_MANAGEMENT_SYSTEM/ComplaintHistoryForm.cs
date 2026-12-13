
using System;
using System.Data;
using System.Windows.Forms;
using Microsoft.Data.SqlClient;
using Complaint_Management_System;

namespace COMPLAINT_MANAGEMENT_SYSTEM
{
    public partial class ComplaintHistoryForm : Form
    {
        private readonly int userId;
        private readonly string userRole;

        public ComplaintHistoryForm(int userId, string userRole)
        {
            InitializeComponent();

            // Logout closes this window and returns to the Login form.
            LogoutHelper.AddLogoutButton(this);

            this.userId = userId;
            this.userRole = userRole.Trim().ToLower();

            btnSearch.Click += btnSearch_Click;
            btnView.Click += btnView_Click;
            dgvHistory.CellClick += dgvHistory_CellClick;

            Validation.PrepareGrid(dgvHistory);
            txtComplaintID.MaxLength = 10;

            // History cannot be edited: the detail boxes only display the selected row.
            txtHistoryID.ReadOnly = true;
            txtChangedAt.ReadOnly = true;
            txtRemarks.ReadOnly = true;
            cmbStatus.Enabled = false;
            cmbChangedBy.Enabled = false;

            // Enter in the Complaint ID box runs Search.
            this.AcceptButton = btnSearch;

            // Use the columns made in the designer (instead of auto-generating a
            // second set of columns), and tell each one which data column to show.
            dgvHistory.AutoGenerateColumns = false;
            colHistoryID.DataPropertyName = "history_id";
            colComplaintID.DataPropertyName = "complaint_id";
            colStatus.DataPropertyName = "status_name";
            colChangedBy.DataPropertyName = "changed_by_name";
            colChangedAt.DataPropertyName = "changed_at";
            colRemarks.DataPropertyName = "remarks";

            LoadHistory();
        }

        // Limits history to what this user may see:
        // admin -> everything, customer -> own complaints, staff -> complaints assigned to them.
        private string AccessFilter(string complaintIdExpression)
        {
            if (userRole == "customer")
                return @" AND EXISTS (
                            SELECT 1 FROM Complaints cx
                            WHERE cx.complaint_id = " + complaintIdExpression + @"
                            AND cx.user_id = @user_id)";

            if (userRole == "staff")
                return @" AND EXISTS (
                            SELECT 1
                            FROM Assignments a
                            INNER JOIN Staff st ON st.staff_id = a.staff_id
                            WHERE a.complaint_id = " + complaintIdExpression + @"
                            AND a.is_active = 1
                            AND st.user_id = @user_id)";

            if (userRole == "admin")
                return "";

            return " AND 1 = 0"; // unknown role sees nothing
        }

        private void LoadHistory()
        {
            try
            {
                using (SqlConnection con = DBConnection.GetConnection())
                {
                    string query = @"
                        SELECT
                            h.history_id,
                            h.complaint_id,
                            s.status_name,
                            u.full_name AS changed_by_name,
                            h.changed_at,
                            h.remarks
                        FROM Complaint_Status_History h
                        INNER JOIN Statuses s
                            ON h.status_id = s.status_id
                        INNER JOIN Users u
                            ON h.changed_by = u.user_id
                        WHERE 1 = 1" + AccessFilter("h.complaint_id") + @"
                        ORDER BY h.changed_at DESC";

                    using (SqlCommand cmd = new SqlCommand(query, con))
                    {
                        if (userRole != "admin")
                            cmd.Parameters.Add("@user_id", SqlDbType.Int).Value = userId;

                        using (SqlDataAdapter da = new SqlDataAdapter(cmd))
                        {
                            DataTable dt = new DataTable();
                            da.Fill(dt);

                            dgvHistory.DataSource = dt;
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void btnView_Click(object? sender, EventArgs e)
        {
            txtComplaintID.Clear();
            ClearDetails();
            LoadHistory();
        }

        // Shows the clicked history row in the boxes above the grid.
        private void dgvHistory_CellClick(object? sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0)
                return;

            DataGridViewRow row = dgvHistory.Rows[e.RowIndex];

            txtHistoryID.Text = row.Cells["colHistoryID"].Value?.ToString() ?? "";
            txtComplaintID.Text = row.Cells["colComplaintID"].Value?.ToString() ?? "";
            txtChangedAt.Text = row.Cells["colChangedAt"].Value?.ToString() ?? "";
            txtRemarks.Text = row.Cells["colRemarks"].Value?.ToString() ?? "";

            ShowInComboBox(cmbStatus, row.Cells["colStatus"].Value?.ToString() ?? "");
            ShowInComboBox(cmbChangedBy, row.Cells["colChangedBy"].Value?.ToString() ?? "");
        }

        // The combo boxes are drop-down lists, so the value must be an item to be shown.
        private static void ShowInComboBox(ComboBox comboBox, string value)
        {
            comboBox.Items.Clear();

            if (value != "")
            {
                comboBox.Items.Add(value);
                comboBox.SelectedIndex = 0;
            }
        }

        private void ClearDetails()
        {
            txtHistoryID.Clear();
            txtChangedAt.Clear();
            txtRemarks.Clear();
            cmbStatus.Items.Clear();
            cmbChangedBy.Items.Clear();
        }

        private void btnSearch_Click(object? sender, EventArgs e)
        {
            if (!int.TryParse(txtComplaintID.Text, out int complaintID))
            {
                MessageBox.Show("Enter a valid Complaint ID.");
                return;
            }

            ClearDetails();

            try
            {
                using (SqlConnection con = DBConnection.GetConnection())
                {
                    string query = @"
                        SELECT *
                        FROM dbo.fn_ComplaintHistory(@complaint_id)
                        WHERE 1 = 1" + AccessFilter("@complaint_id") + @"
                        ORDER BY changed_at DESC";

                    using (SqlCommand cmd = new SqlCommand(query, con))
                    {
                        cmd.Parameters.Add("@complaint_id", SqlDbType.Int).Value =
                            complaintID;

                        if (userRole != "admin")
                            cmd.Parameters.Add("@user_id", SqlDbType.Int).Value = userId;

                        using (SqlDataAdapter da = new SqlDataAdapter(cmd))
                        {
                            DataTable dt = new DataTable();
                            da.Fill(dt);

                            dgvHistory.DataSource = dt;

                            if (dt.Rows.Count == 0)
                            {
                                MessageBox.Show(
                                    "No history found for this Complaint ID (or you do not have access to it).");
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }
    }
}
