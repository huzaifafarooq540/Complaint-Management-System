using System;
using System.Data;
using System.Windows.Forms;
using Microsoft.Data.SqlClient;
using Complaint_Management_System;

namespace COMPLAINT_MANAGEMENT_SYSTEM
{
    public partial class AssignmentsForm : Form
    {
        private readonly int userId;
        private readonly string userRole;
        private int staffId;

        // Shown in the Load event. Calling Close() inside the constructor disposes
        // the form, and the Dashboard's ShowDialog() then crashed.
        private string? startupError = null;

        public AssignmentsForm(int userId, string userRole)
        {
            InitializeComponent();

            // Logout closes this window and returns to the Login form.
            LogoutHelper.AddLogoutButton(this);

            this.userId = userId;
            this.userRole = userRole.Trim().ToLower();

            Load += AssignmentsForm_Load;

            if (this.userRole != "admin" && this.userRole != "staff")
            {
                startupError = "You are not authorized to access Assignments.";
                return;
            }

            cmbActive.Items.Clear();
            cmbActive.Items.Add("Active");
            cmbActive.Items.Add("Inactive");

            // Editable so an ID can be typed and searched.
            txtAssignmentID.ReadOnly = false;
            txtAssignmentID.MaxLength = 10;
            txtRemarks.MaxLength = 255;
            Validation.PrepareGrid(dgvAssignments);

            btnInsert.Click += btnInsert_Click;
            btnView.Click += btnView_Click;
            btnUpdate.Click += btnUpdate_Click;
            btnDelete.Click += btnDelete_Click;
            btnSearch.Click += btnSearch_Click;
            btnClear.Click += btnClear_Click;
            dgvAssignments.CellClick += dgvAssignments_CellClick;

            if (this.userRole == "staff")
            {
                if (!LoadStaffId())
                {
                    startupError = "Staff profile not found. Ask the administrator to add you on the Staff screen.";
                    return;
                }

                btnInsert.Visible = false;
                btnUpdate.Visible = false;
                btnDelete.Visible = false;

                cmbComplaint.Enabled = false;
                cmbStaff.Enabled = false;
                cmbPriority.Enabled = false;
                cmbActive.Enabled = false;
                txtRemarks.ReadOnly = true;
            }
            else
            {
                LoadComplaints();
                LoadStaff();
                LoadPriorities();
            }

            LoadAssignments();
        }

        private void AssignmentsForm_Load(object? sender, EventArgs e)
        {
            if (startupError != null)
            {
                MessageBox.Show(startupError);
                Close();
            }
        }

        private bool LoadStaffId()
        {
            try
            {
                using (SqlConnection con = DBConnection.GetConnection())
                {
                    string query = @"
                        SELECT TOP 1 staff_id
                        FROM Staff
                        WHERE user_id = @userId
                        AND is_active = 1
                        ORDER BY staff_id";

                    using (SqlCommand cmd = new SqlCommand(query, con))
                    {
                        cmd.Parameters.Add("@userId", SqlDbType.Int).Value = userId;
                        con.Open();

                        object? result = cmd.ExecuteScalar();

                        if (result == null || result == DBNull.Value)
                            return false;

                        staffId = Convert.ToInt32(result);
                        return true;
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
                return false;
            }
        }

        private void LoadComplaints()
        {
            try
            {
                using (SqlConnection con = DBConnection.GetConnection())
                {
                    string query = @"
                        SELECT complaint_id,
                               CAST(complaint_id AS VARCHAR(10)) + ' - ' + title AS complaint_text
                        FROM Complaints
                        WHERE is_active = 1
                        ORDER BY complaint_id";

                    using (SqlDataAdapter da = new SqlDataAdapter(query, con))
                    {
                        DataTable dt = new DataTable();
                        da.Fill(dt);

                        cmbComplaint.DataSource = dt;
                        cmbComplaint.DisplayMember = "complaint_text";
                        cmbComplaint.ValueMember = "complaint_id";
                        cmbComplaint.SelectedIndex = -1;
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void LoadStaff()
        {
            try
            {
                using (SqlConnection con = DBConnection.GetConnection())
                {
                    string query = @"
                        SELECT s.staff_id, u.full_name
                        FROM Staff s
                        INNER JOIN Users u ON s.user_id = u.user_id
                        WHERE s.is_active = 1 AND u.is_active = 1";

                    using (SqlDataAdapter da = new SqlDataAdapter(query, con))
                    {
                        DataTable dt = new DataTable();
                        da.Fill(dt);

                        cmbStaff.DataSource = dt;
                        cmbStaff.DisplayMember = "full_name";
                        cmbStaff.ValueMember = "staff_id";
                        cmbStaff.SelectedIndex = -1;
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void LoadPriorities()
        {
            try
            {
                using (SqlConnection con = DBConnection.GetConnection())
                {
                    string query = @"
                        SELECT priority_id, priority_name
                        FROM Priorities
                        WHERE is_active = 1
                        ORDER BY level";

                    using (SqlDataAdapter da = new SqlDataAdapter(query, con))
                    {
                        DataTable dt = new DataTable();
                        da.Fill(dt);

                        cmbPriority.DataSource = dt;
                        cmbPriority.DisplayMember = "priority_name";
                        cmbPriority.ValueMember = "priority_id";
                        cmbPriority.SelectedIndex = -1;
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void LoadAssignments()
        {
            try
            {
                using (SqlConnection con = DBConnection.GetConnection())
                {
                    // One query with JOINs gets the complaint title, staff name and
                    // priority name together (before, 2 extra queries ran for every row).
                    string query = @"
                        SELECT
                            a.assignment_id,
                            CAST(a.complaint_id AS VARCHAR(10)) + ' - ' + c.title AS complaint_text,
                            u.full_name AS staff_name,
                            p.priority_name,
                            a.assigned_at,
                            a.remarks,
                            CASE WHEN a.is_active = 1
                                THEN 'Active' ELSE 'Inactive' END AS active_status
                        FROM Assignments a
                        INNER JOIN Complaints c ON c.complaint_id = a.complaint_id
                        INNER JOIN Staff s ON s.staff_id = a.staff_id
                        INNER JOIN Users u ON u.user_id = s.user_id
                        INNER JOIN Priorities p ON p.priority_id = a.priority_id";

                    if (userRole == "staff")
                    {
                        query += " WHERE a.staff_id = @staffId";
                    }

                    query += " ORDER BY a.assignment_id DESC";

                    using (SqlCommand cmd = new SqlCommand(query, con))
                    {
                        if (userRole == "staff")
                        {
                            cmd.Parameters.Add("@staffId", SqlDbType.Int).Value = staffId;
                        }

                        using (SqlDataAdapter da = new SqlDataAdapter(cmd))
                        {
                            DataTable dt = new DataTable();
                            da.Fill(dt);

                            dgvAssignments.Rows.Clear();

                            foreach (DataRow row in dt.Rows)
                            {
                                dgvAssignments.Rows.Add(
                                    row["assignment_id"],
                                    row["complaint_text"],
                                    row["staff_name"],
                                    row["priority_name"],
                                    row["assigned_at"],
                                    row["remarks"],
                                    row["active_status"]
                                );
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

        private void btnInsert_Click(object? sender, EventArgs e)
        {
            if (userRole != "admin")
                return;

            if (cmbComplaint.SelectedValue == null ||
                cmbStaff.SelectedValue == null ||
                cmbPriority.SelectedValue == null)
            {
                MessageBox.Show("Select complaint, staff and priority.");
                return;
            }

            try
            {
                using (SqlConnection con = DBConnection.GetConnection())
                {
                    using (SqlCommand cmd = new SqlCommand("usp_AssignComplaint", con))
                    {
                        cmd.CommandType = CommandType.StoredProcedure;

                        cmd.Parameters.Add("@complaint_id", SqlDbType.Int).Value =
                            Convert.ToInt32(cmbComplaint.SelectedValue);

                        cmd.Parameters.Add("@staff_id", SqlDbType.Int).Value =
                            Convert.ToInt32(cmbStaff.SelectedValue);

                        cmd.Parameters.Add("@priority_id", SqlDbType.Int).Value =
                            Convert.ToInt32(cmbPriority.SelectedValue);

                        cmd.Parameters.Add("@remarks", SqlDbType.VarChar, 255).Value =
                            string.IsNullOrWhiteSpace(txtRemarks.Text)
                            ? DBNull.Value : txtRemarks.Text.Trim();

                        // Lets the procedure set the complaint status to "Assigned"
                        // and record who did it in the status history.
                        cmd.Parameters.Add("@assigned_by", SqlDbType.Int).Value = userId;

                        con.Open();
                        cmd.ExecuteNonQuery();
                    }
                }

                MessageBox.Show("Complaint assigned successfully.");
                ClearFields();
                LoadAssignments();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void btnView_Click(object? sender, EventArgs e)
        {
            LoadAssignments();
        }

        private void btnUpdate_Click(object? sender, EventArgs e)
        {
            if (userRole != "admin")
                return;

            if (!int.TryParse(txtAssignmentID.Text, out int assignmentID))
            {
                MessageBox.Show("Select an assignment first.");
                return;
            }

            if (cmbComplaint.SelectedValue == null ||
                cmbStaff.SelectedValue == null ||
                cmbPriority.SelectedValue == null)
            {
                MessageBox.Show("Select complaint, staff and priority.");
                return;
            }

            try
            {
                using (SqlConnection con = DBConnection.GetConnection())
                {
                    // Refuse to make a second ACTIVE assignment for the same complaint.
                    string query = @"
                        -- Deactivating goes through Delete, which also resets the complaint status.
                        IF @active = 0 AND EXISTS (SELECT 1 FROM Assignments
                                                   WHERE assignment_id = @id AND is_active = 1)
                        BEGIN
                            RAISERROR('To deactivate an assignment use the Delete button.', 16, 1);
                            RETURN;
                        END

                        IF @active = 1 AND EXISTS (
                            SELECT 1 FROM Assignments
                            WHERE complaint_id = @complaint
                            AND is_active = 1
                            AND assignment_id <> @id)
                        BEGIN
                            RAISERROR('This complaint already has another active assignment.', 16, 1);
                            RETURN;
                        END

                        UPDATE Assignments
                        SET complaint_id = @complaint,
                            staff_id = @staff,
                            priority_id = @priority,
                            remarks = @remarks,
                            is_active = @active
                        WHERE assignment_id = @id";

                    using (SqlCommand cmd = new SqlCommand(query, con))
                    {
                        cmd.Parameters.Add("@id", SqlDbType.Int).Value = assignmentID;
                        cmd.Parameters.Add("@complaint", SqlDbType.Int).Value =
                            Convert.ToInt32(cmbComplaint.SelectedValue);
                        cmd.Parameters.Add("@staff", SqlDbType.Int).Value =
                            Convert.ToInt32(cmbStaff.SelectedValue);
                        cmd.Parameters.Add("@priority", SqlDbType.Int).Value =
                            Convert.ToInt32(cmbPriority.SelectedValue);
                        cmd.Parameters.Add("@remarks", SqlDbType.VarChar, 255).Value =
                            string.IsNullOrWhiteSpace(txtRemarks.Text)
                            ? DBNull.Value : txtRemarks.Text.Trim();
                        // Blank counts as Active (only "Inactive" deactivates).
                        cmd.Parameters.Add("@active", SqlDbType.Bit).Value =
                            cmbActive.Text != "Inactive";

                        con.Open();

                        if (cmd.ExecuteNonQuery() == 0)
                        {
                            MessageBox.Show("Assignment not found.");
                            return;
                        }
                    }
                }

                MessageBox.Show("Assignment updated successfully.");
                ClearFields();
                LoadAssignments();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void btnDelete_Click(object? sender, EventArgs e)
        {
            if (userRole != "admin")
                return;

            if (!int.TryParse(txtAssignmentID.Text, out int assignmentID))
            {
                MessageBox.Show("Select an assignment first.");
                return;
            }

            DialogResult result = MessageBox.Show(
                "Are you sure you want to deactivate assignment " + assignmentID + "?",
                "Confirm",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (result == DialogResult.Yes)
            {
                try
                {
                    using (SqlConnection con = DBConnection.GetConnection())
                    {
                        // Deactivate the assignment. If the complaint is left with no active
                        // assignment and is still "Assigned", put it back to "Pending" (with a
                        // history row) so it shows up again as waiting to be assigned.
                        string query = @"
                            SET XACT_ABORT ON;

                            IF NOT EXISTS (SELECT 1 FROM Assignments
                                           WHERE assignment_id = @id AND is_active = 1)
                            BEGIN
                                RAISERROR('Assignment not found or already inactive.', 16, 1);
                                RETURN;
                            END

                            DECLARE @complaint INT =
                                (SELECT complaint_id FROM Assignments WHERE assignment_id = @id);

                            DECLARE @pending INT =
                                (SELECT TOP 1 status_id FROM Statuses
                                 WHERE status_name = 'Pending' AND is_active = 1
                                 ORDER BY status_id);

                            BEGIN TRANSACTION;

                            UPDATE Assignments SET is_active = 0 WHERE assignment_id = @id;

                            IF @pending IS NOT NULL
                               AND NOT EXISTS (SELECT 1 FROM Assignments
                                               WHERE complaint_id = @complaint AND is_active = 1)
                               AND EXISTS (SELECT 1 FROM Complaints c
                                           INNER JOIN Statuses s ON s.status_id = c.status_id
                                           WHERE c.complaint_id = @complaint
                                           AND c.is_active = 1
                                           AND s.status_name = 'Assigned')
                            BEGIN
                                UPDATE Complaints
                                SET status_id = @pending, updated_at = GETDATE()
                                WHERE complaint_id = @complaint;

                                INSERT INTO Complaint_Status_History
                                    (complaint_id, status_id, changed_by, remarks)
                                VALUES
                                    (@complaint, @pending, @user,
                                     'Assignment removed - waiting to be assigned again');
                            END

                            COMMIT TRANSACTION;";

                        using (SqlCommand cmd = new SqlCommand(query, con))
                        {
                            cmd.Parameters.Add("@id", SqlDbType.Int).Value = assignmentID;
                            cmd.Parameters.Add("@user", SqlDbType.Int).Value = userId;

                            con.Open();
                            cmd.ExecuteNonQuery();
                        }
                    }

                    MessageBox.Show("Assignment deactivated successfully.");
                    ClearFields();
                    LoadAssignments();
                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.Message);
                }
            }
        }

        private void btnSearch_Click(object? sender, EventArgs e)
        {
            if (!int.TryParse(txtAssignmentID.Text, out int assignmentID))
            {
                MessageBox.Show("Enter a valid Assignment ID.");
                return;
            }

            if (!LoadAssignmentDetails(assignmentID))
            {
                MessageBox.Show("Assignment not found or you are not authorized to view it.");
            }
        }

        // Fills the fields for one assignment. Used by Search and by row click.
        private bool LoadAssignmentDetails(int assignmentID)
        {
            try
            {
                using (SqlConnection con = DBConnection.GetConnection())
                {
                    string query = @"
                        SELECT assignment_id, complaint_id, staff_id,
                               priority_id, remarks, is_active
                        FROM Assignments
                        WHERE assignment_id = @id";

                    if (userRole == "staff")
                    {
                        query += " AND staff_id = @staffId";
                    }

                    using (SqlCommand cmd = new SqlCommand(query, con))
                    {
                        cmd.Parameters.Add("@id", SqlDbType.Int).Value = assignmentID;

                        if (userRole == "staff")
                        {
                            cmd.Parameters.Add("@staffId", SqlDbType.Int).Value = staffId;
                        }

                        con.Open();

                        using (SqlDataReader reader = cmd.ExecuteReader())
                        {
                            if (!reader.Read())
                                return false;

                            txtAssignmentID.Text = reader["assignment_id"].ToString();
                            txtRemarks.Text = reader["remarks"] == DBNull.Value
                                ? "" : reader["remarks"].ToString();

                            if (userRole == "admin")
                            {
                                cmbComplaint.SelectedValue = reader["complaint_id"];
                                cmbStaff.SelectedValue = reader["staff_id"];
                                cmbPriority.SelectedValue = reader["priority_id"];
                                cmbActive.Text = Convert.ToBoolean(reader["is_active"])
                                    ? "Active" : "Inactive";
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

        private void dgvAssignments_CellClick(object? sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0)
                return;

            if (int.TryParse(dgvAssignments.Rows[e.RowIndex].Cells[0].Value?.ToString(),
                             out int assignmentID))
            {
                LoadAssignmentDetails(assignmentID);
            }
        }

        private void btnClear_Click(object? sender, EventArgs e)
        {
            ClearFields();
        }

        private void ClearFields()
        {
            txtAssignmentID.Clear();
            txtRemarks.Clear();

            if (userRole == "admin")
            {
                cmbComplaint.SelectedIndex = -1;
                cmbStaff.SelectedIndex = -1;
                cmbPriority.SelectedIndex = -1;
                cmbActive.SelectedIndex = -1;
            }
        }
    }
}
