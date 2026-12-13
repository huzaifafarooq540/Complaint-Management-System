
using System;
using System.Data;
using System.Windows.Forms;
using Microsoft.Data.SqlClient;
using Complaint_Management_System;

namespace COMPLAINT_MANAGEMENT_SYSTEM
{
    public partial class ComplaintsForm : Form
    {
        private readonly int userId;
        private readonly string userRole;

        // The complaint currently loaded into the fields (by row click or Search).
        // Update only works on this complaint, and the status is compared with
        // loadedStatusId to decide whether a status change must be saved.
        private int loadedComplaintId = 0;
        private int loadedStatusId = 0;

        // Shown when the form cannot open (checked in the Load event, because
        // calling Close() inside the constructor disposes the form and crashes ShowDialog).
        private string? startupError = null;

        public ComplaintsForm(int userId, string userRole)
        {
            InitializeComponent();

            // Logout closes this window and returns to the Login form.
            LogoutHelper.AddLogoutButton(this);

            this.userId = userId;
            this.userRole = userRole.Trim().ToLower();

            Load += ComplaintsForm_Load;

            if (this.userRole != "admin" && this.userRole != "customer" && this.userRole != "staff")
            {
                startupError = "Invalid user role.";
                return;
            }

            // The ID box stays editable so the user can type an ID and press Search.
            txtComplaintID.ReadOnly = false;
            txtComplaintID.MaxLength = 10;
            txtComplaintTitle.MaxLength = 150;
            Validation.PrepareGrid(dgvComplaints);

            cmbActive.Items.Clear();
            cmbActive.Items.Add("Active");
            cmbActive.Items.Add("Inactive");

            btnInsert.Click += btnInsert_Click;
            btnView.Click += btnView_Click;
            btnUpdate.Click += btnUpdate_Click;
            btnDelete.Click += btnDelete_Click;
            btnSearch.Click += btnSearch_Click;
            btnClear.Click += btnClear_Click;
            dgvComplaints.CellClick += dgvComplaints_CellClick;

            ApplyPermissions();

            LoadCustomers();
            LoadCategories();
            LoadStatuses();
            LoadComplaints();
        }

        private void ComplaintsForm_Load(object? sender, EventArgs e)
        {
            if (startupError != null)
            {
                MessageBox.Show(startupError);
                Close();
            }
        }

        private void ApplyPermissions()
        {
            if (userRole == "admin")
            {
                btnInsert.Visible = true;
                btnUpdate.Visible = true;
                btnDelete.Visible = true;

                cmbCustomer.Visible = true;
                lblCustomer.Visible = true;
                cmbCustomer.Enabled = true;

                cmbStatus.Visible = true;
                lblStatus.Visible = true;
                cmbStatus.Enabled = true;

                // Active status is display-only here; use Delete to deactivate a complaint.
                cmbActive.Visible = true;
                lblActive.Visible = true;
                cmbActive.Enabled = false;

                txtComplaintTitle.ReadOnly = false;
                txtDescription.ReadOnly = false;
                cmbCategory.Enabled = true;
            }
            else if (userRole == "customer")
            {
                btnInsert.Visible = true;
                btnUpdate.Visible = false;
                btnDelete.Visible = false;

                txtComplaintTitle.Enabled = true;
                txtComplaintTitle.ReadOnly = false;

                txtDescription.Enabled = true;
                txtDescription.ReadOnly = false;

                cmbCategory.Enabled = true;

                cmbCustomer.Visible = false;
                lblCustomer.Visible = false;

                cmbStatus.Visible = false;
                lblStatus.Visible = false;

                cmbActive.Visible = false;
                lblActive.Visible = false;
            }
            else if (userRole == "staff")
            {
                // Staff can only change the STATUS of complaints assigned to them.
                btnInsert.Visible = false;
                btnUpdate.Visible = true;
                btnUpdate.Text = "Update Status";
                btnDelete.Visible = false;

                txtComplaintTitle.ReadOnly = true;
                txtDescription.ReadOnly = true;

                cmbCustomer.Enabled = false;
                cmbCategory.Enabled = false;
                cmbStatus.Enabled = true;
                cmbActive.Enabled = false;
            }
        }

        private void LoadCustomers()
        {
            try
            {
                using (SqlConnection con = DBConnection.GetConnection())
                {
                    string query = @"
                        SELECT user_id, full_name
                        FROM Users
                        WHERE role = 'Customer'
                        AND is_active = 1";

                    using (SqlDataAdapter da = new SqlDataAdapter(query, con))
                    {
                        DataTable dt = new DataTable();
                        da.Fill(dt);

                        cmbCustomer.DataSource = dt;
                        cmbCustomer.DisplayMember = "full_name";
                        cmbCustomer.ValueMember = "user_id";
                        cmbCustomer.SelectedIndex = -1;
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void LoadCategories()
        {
            try
            {
                using (SqlConnection con = DBConnection.GetConnection())
                {
                    string query = @"
                        SELECT category_id, category_name
                        FROM Categories
                        WHERE is_active = 1";

                    using (SqlDataAdapter da = new SqlDataAdapter(query, con))
                    {
                        DataTable dt = new DataTable();
                        da.Fill(dt);

                        cmbCategory.DataSource = dt;
                        cmbCategory.DisplayMember = "category_name";
                        cmbCategory.ValueMember = "category_id";
                        cmbCategory.SelectedIndex = -1;
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void LoadStatuses()
        {
            try
            {
                using (SqlConnection con = DBConnection.GetConnection())
                {
                    string query = @"
                        SELECT status_id, status_name
                        FROM Statuses
                        WHERE is_active = 1";

                    using (SqlDataAdapter da = new SqlDataAdapter(query, con))
                    {
                        DataTable dt = new DataTable();
                        da.Fill(dt);

                        cmbStatus.DataSource = dt;
                        cmbStatus.DisplayMember = "status_name";
                        cmbStatus.ValueMember = "status_id";
                        cmbStatus.SelectedIndex = -1;
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        // Extra WHERE condition so each role only sees its own complaints:
        // customer -> complaints they submitted, staff -> complaints actively assigned to them.
        private string RoleFilter(string complaintAlias)
        {
            if (userRole == "customer")
                return " AND " + complaintAlias + ".user_id = @user_id";

            if (userRole == "staff")
                return @" AND EXISTS (
                            SELECT 1
                            FROM Assignments a
                            INNER JOIN Staff st ON st.staff_id = a.staff_id
                            WHERE a.complaint_id = " + complaintAlias + @".complaint_id
                            AND a.is_active = 1
                            AND st.user_id = @user_id)";

            return "";
        }

        private void LoadComplaints()
        {
            try
            {
                using (SqlConnection con = DBConnection.GetConnection())
                {
                    string query = @"
                        SELECT
                            c.complaint_id,
                            cat.category_name,
                            c.title,
                            c.description,
                            s.status_name,
                            c.created_at,
                            CASE
                                WHEN c.is_active = 1 THEN 'Active'
                                ELSE 'Inactive'
                            END AS active_status
                        FROM Complaints c
                        INNER JOIN Categories cat
                            ON c.category_id = cat.category_id
                        INNER JOIN Statuses s
                            ON c.status_id = s.status_id
                        WHERE 1 = 1" + RoleFilter("c") + @"
                        ORDER BY c.complaint_id DESC";

                    using (SqlCommand cmd = new SqlCommand(query, con))
                    {
                        if (userRole != "admin")
                        {
                            cmd.Parameters.Add("@user_id", SqlDbType.Int).Value = userId;
                        }

                        using (SqlDataAdapter da = new SqlDataAdapter(cmd))
                        {
                            DataTable dt = new DataTable();
                            da.Fill(dt);

                            dgvComplaints.Rows.Clear();

                            foreach (DataRow row in dt.Rows)
                            {
                                dgvComplaints.Rows.Add(
                                    row["complaint_id"],
                                    row["category_name"],
                                    row["title"],
                                    row["description"],
                                    row["status_name"],
                                    row["created_at"],
                                    row["active_status"]
                                );
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Unable to load complaints: " + ex.Message);
            }
        }

        // Loads one complaint into the fields. Used by both Search and row click.
        // Returns false if it does not exist or this user is not allowed to see it.
        private bool LoadComplaintDetails(int complaintID)
        {
            try
            {
                using (SqlConnection con = DBConnection.GetConnection())
                {
                    string query = @"
                        SELECT
                            c.complaint_id,
                            c.user_id,
                            c.category_id,
                            c.title,
                            c.description,
                            c.status_id,
                            c.is_active
                        FROM Complaints c
                        WHERE c.complaint_id = @id" + RoleFilter("c");

                    using (SqlCommand cmd = new SqlCommand(query, con))
                    {
                        cmd.Parameters.Add("@id", SqlDbType.Int).Value = complaintID;

                        if (userRole != "admin")
                        {
                            cmd.Parameters.Add("@user_id", SqlDbType.Int).Value = userId;
                        }

                        con.Open();

                        using (SqlDataReader reader = cmd.ExecuteReader())
                        {
                            if (!reader.Read())
                                return false;

                            txtComplaintID.Text = reader["complaint_id"].ToString();
                            txtComplaintTitle.Text = reader["title"].ToString();

                            txtDescription.Text =
                                reader["description"] == DBNull.Value
                                ? ""
                                : reader["description"].ToString();

                            cmbCategory.SelectedValue = reader["category_id"];

                            if (userRole != "customer")
                            {
                                cmbCustomer.SelectedValue = reader["user_id"];
                                cmbStatus.SelectedValue = reader["status_id"];
                            }

                            cmbActive.Text =
                                Convert.ToBoolean(reader["is_active"])
                                ? "Active"
                                : "Inactive";

                            loadedComplaintId = complaintID;
                            loadedStatusId = Convert.ToInt32(reader["status_id"]);

                            // Customers cannot edit a saved complaint: lock the fields
                            // until Clear is pressed.
                            if (userRole == "customer")
                            {
                                txtComplaintTitle.ReadOnly = true;
                                txtDescription.ReadOnly = true;
                                cmbCategory.Enabled = false;
                            }

                            return true;
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
                return false;
            }
        }

        private void btnInsert_Click(object? sender, EventArgs e)
        {
            if (userRole != "admin" && userRole != "customer")
            {
                MessageBox.Show("You are not allowed to submit complaints.");
                return;
            }

            // Fields show a complaint that is already saved (row click / Search).
            if (loadedComplaintId != 0)
            {
                MessageBox.Show("This complaint is already saved. Press Clear to write a new complaint.");
                return;
            }

            if (cmbCategory.SelectedValue == null ||
                string.IsNullOrWhiteSpace(txtComplaintTitle.Text) ||
                string.IsNullOrWhiteSpace(txtDescription.Text))
            {
                MessageBox.Show("Please enter Title, Category and Description.");
                return;
            }

            int complaintUserId;

            if (userRole == "customer")
            {
                complaintUserId = userId;
            }
            else
            {
                if (cmbCustomer.SelectedValue == null)
                {
                    MessageBox.Show("Please select a Customer.");
                    return;
                }

                complaintUserId = Convert.ToInt32(cmbCustomer.SelectedValue);
            }

            try
            {
                using (SqlConnection con = DBConnection.GetConnection())
                {
                    using (SqlCommand cmd = new SqlCommand("usp_AddComplaint", con))
                    {
                        cmd.CommandType = CommandType.StoredProcedure;

                        cmd.Parameters.Add("@user_id", SqlDbType.Int).Value =
                            complaintUserId;

                        cmd.Parameters.Add("@category_id", SqlDbType.Int).Value =
                            Convert.ToInt32(cmbCategory.SelectedValue);

                        cmd.Parameters.Add("@title", SqlDbType.VarChar, 150).Value =
                            txtComplaintTitle.Text.Trim();

                        cmd.Parameters.Add("@description", SqlDbType.VarChar, -1).Value =
                            txtDescription.Text.Trim();

                        con.Open();
                        cmd.ExecuteNonQuery();
                    }
                }

                MessageBox.Show("Complaint submitted successfully.");

                ClearFields();
                LoadComplaints();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void btnView_Click(object? sender, EventArgs e)
        {
            LoadComplaints();
        }

        private void btnUpdate_Click(object? sender, EventArgs e)
        {
            if (userRole != "admin" && userRole != "staff")
            {
                MessageBox.Show("You are not allowed to update complaints.");
                return;
            }

            if (!int.TryParse(txtComplaintID.Text, out int complaintID) ||
                complaintID != loadedComplaintId)
            {
                MessageBox.Show("Select a complaint from the table (or Search for it) first.");
                return;
            }

            if (cmbStatus.SelectedValue == null)
            {
                MessageBox.Show("Please select a Status.");
                return;
            }

            int newStatusId = Convert.ToInt32(cmbStatus.SelectedValue);
            bool statusChanged = newStatusId != loadedStatusId;

            if (userRole == "staff" && !statusChanged)
            {
                MessageBox.Show("Choose a different status to update.");
                return;
            }

            if (userRole == "admin" &&
                (cmbCategory.SelectedValue == null ||
                 string.IsNullOrWhiteSpace(txtComplaintTitle.Text) ||
                 string.IsNullOrWhiteSpace(txtDescription.Text)))
            {
                MessageBox.Show("Complete all required fields.");
                return;
            }

            string remarks = "";

            if (statusChanged)
            {
                string? answer = AskForRemarks(
                    "Remarks for the status change to \"" + cmbStatus.Text + "\":");

                if (answer == null)
                    return; // user pressed Cancel

                remarks = answer.Trim();

                if (remarks.Length > 255)
                    remarks = remarks.Substring(0, 255);
            }

            try
            {
                using (SqlConnection con = DBConnection.GetConnection())
                {
                    con.Open();

                    // Both saves happen in one transaction: either everything is saved or nothing.
                    using SqlTransaction transaction = con.BeginTransaction();

                    // Admin: save title, description and category.
                    if (userRole == "admin")
                    {
                        using (SqlCommand cmd = new SqlCommand("usp_UpdateComplaint", con, transaction))
                        {
                            cmd.CommandType = CommandType.StoredProcedure;

                            cmd.Parameters.Add("@complaint_id", SqlDbType.Int).Value =
                                complaintID;

                            cmd.Parameters.Add("@category_id", SqlDbType.Int).Value =
                                Convert.ToInt32(cmbCategory.SelectedValue);

                            cmd.Parameters.Add("@title", SqlDbType.VarChar, 150).Value =
                                txtComplaintTitle.Text.Trim();

                            cmd.Parameters.Add("@description", SqlDbType.VarChar, -1).Value =
                                txtDescription.Text.Trim();

                            cmd.ExecuteNonQuery();
                        }
                    }

                    // Admin and staff: save the status change and its history row.
                    if (statusChanged)
                    {
                        using (SqlCommand cmd = new SqlCommand("usp_UpdateComplaintStatus", con, transaction))
                        {
                            cmd.CommandType = CommandType.StoredProcedure;

                            cmd.Parameters.Add("@complaint_id", SqlDbType.Int).Value =
                                complaintID;

                            cmd.Parameters.Add("@status_id", SqlDbType.Int).Value =
                                newStatusId;

                            cmd.Parameters.Add("@changed_by", SqlDbType.Int).Value =
                                userId;

                            cmd.Parameters.Add("@remarks", SqlDbType.VarChar, 255).Value =
                                remarks == "" ? DBNull.Value : remarks;

                            cmd.ExecuteNonQuery();
                        }
                    }

                    transaction.Commit();
                }

                MessageBox.Show(userRole == "staff"
                    ? "Complaint status updated successfully."
                    : "Complaint updated successfully.");

                ClearFields();
                LoadComplaints();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        // Small pop-up asking for remarks. Returns null if the user cancels.
        private static string? AskForRemarks(string prompt)
        {
            using (Form dialog = new Form())
            {
                dialog.Text = "Status Change";
                dialog.FormBorderStyle = FormBorderStyle.FixedDialog;
                dialog.StartPosition = FormStartPosition.CenterParent;
                dialog.MinimizeBox = false;
                dialog.MaximizeBox = false;
                dialog.ClientSize = new System.Drawing.Size(420, 150);
                dialog.Font = new System.Drawing.Font("Segoe UI", 10);

                Label lblPrompt = new Label
                {
                    Text = prompt,
                    Location = new System.Drawing.Point(15, 15),
                    Size = new System.Drawing.Size(390, 25)
                };

                TextBox txtInput = new TextBox
                {
                    Location = new System.Drawing.Point(15, 45),
                    Size = new System.Drawing.Size(390, 30),
                    MaxLength = 255
                };

                Button btnOk = new Button
                {
                    Text = "OK",
                    DialogResult = DialogResult.OK,
                    Location = new System.Drawing.Point(215, 95),
                    Size = new System.Drawing.Size(90, 35)
                };

                Button btnCancel = new Button
                {
                    Text = "Cancel",
                    DialogResult = DialogResult.Cancel,
                    Location = new System.Drawing.Point(315, 95),
                    Size = new System.Drawing.Size(90, 35)
                };

                dialog.Controls.AddRange(new Control[] { lblPrompt, txtInput, btnOk, btnCancel });
                dialog.AcceptButton = btnOk;
                dialog.CancelButton = btnCancel;

                return dialog.ShowDialog() == DialogResult.OK ? txtInput.Text : null;
            }
        }

        private void btnDelete_Click(object? sender, EventArgs e)
        {
            if (userRole != "admin")
            {
                MessageBox.Show("You are not allowed to deactivate complaints.");
                return;
            }

            if (!int.TryParse(txtComplaintID.Text, out int complaintID))
            {
                MessageBox.Show("Select a complaint first.");
                return;
            }

            DialogResult result = MessageBox.Show(
                "Are you sure you want to deactivate complaint " + complaintID + "?",
                "Confirm",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (result == DialogResult.Yes)
            {
                try
                {
                    using (SqlConnection con = DBConnection.GetConnection())
                    {
                        using (SqlCommand cmd = new SqlCommand("usp_DeactivateComplaint", con))
                        {
                            cmd.CommandType = CommandType.StoredProcedure;

                            cmd.Parameters.Add("@complaint_id", SqlDbType.Int).Value =
                                complaintID;

                            con.Open();
                            cmd.ExecuteNonQuery();
                        }
                    }

                    MessageBox.Show("Complaint deactivated successfully.");

                    ClearFields();
                    LoadComplaints();
                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.Message);
                }
            }
        }

        private void btnSearch_Click(object? sender, EventArgs e)
        {
            if (!int.TryParse(txtComplaintID.Text, out int complaintID))
            {
                MessageBox.Show("Enter a valid Complaint ID.");
                return;
            }

            if (!LoadComplaintDetails(complaintID))
            {
                loadedComplaintId = 0;
                MessageBox.Show("Complaint not found or access denied.");
            }
        }

        private void dgvComplaints_CellClick(object? sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0)
                return;

            DataGridViewRow row = dgvComplaints.Rows[e.RowIndex];

            if (int.TryParse(row.Cells[0].Value?.ToString(), out int complaintID))
            {
                LoadComplaintDetails(complaintID);
            }
        }

        private void btnClear_Click(object? sender, EventArgs e)
        {
            ClearFields();
        }

        private void ClearFields()
        {
            loadedComplaintId = 0;
            loadedStatusId = 0;

            txtComplaintID.Clear();
            txtComplaintTitle.Clear();
            txtDescription.Clear();

            if (userRole != "customer")
            {
                cmbCustomer.SelectedIndex = -1;
            }

            cmbCategory.SelectedIndex = -1;
            cmbStatus.SelectedIndex = -1;
            cmbActive.SelectedIndex = -1;

            txtComplaintTitle.ReadOnly = userRole == "staff";
            txtDescription.ReadOnly = userRole == "staff";

            txtComplaintTitle.Enabled = true;
            txtDescription.Enabled = true;
            cmbCategory.Enabled = userRole != "staff";
        }
    }
}
