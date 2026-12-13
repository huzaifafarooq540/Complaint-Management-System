
using System;
using System.Data;
using System.Windows.Forms;
using Microsoft.Data.SqlClient;
using Complaint_Management_System;

namespace COMPLAINT_MANAGEMENT_SYSTEM
{
    public partial class StatusesForm : Form
    {
        public StatusesForm()
        {
            InitializeComponent();

            // Logout closes this window and returns to the Login form.
            LogoutHelper.AddLogoutButton(this);

            // Limit typing to the size of the database columns.
            txtStatusID.MaxLength = 10;
            txtStatusName.MaxLength = 50;
            txtDescription.MaxLength = 255;
            Validation.PrepareGrid(dgvStatuses);

            cmbActive.Items.Clear();
            cmbActive.Items.Add("Active");
            cmbActive.Items.Add("Inactive");

            // Editable so an ID can be typed and searched.
            txtStatusID.ReadOnly = false;

            btnInsert.Click += btnInsert_Click;
            btnView.Click += btnView_Click;
            btnUpdate.Click += btnUpdate_Click;
            btnDelete.Click += btnDelete_Click;
            btnSearch.Click += btnSearch_Click;
            btnClear.Click += btnClear_Click;
            dgvStatuses.CellClick += dgvStatuses_CellClick;

            LoadStatuses();
        }

        private void LoadStatuses()
        {
            try
            {
                using (SqlConnection con = DBConnection.GetConnection())
                {
                    string query = @"
                        SELECT status_id, status_name, description,
                        CASE WHEN is_active = 1 THEN 'Active'
                        ELSE 'Inactive' END AS active_status
                        FROM Statuses
                        ORDER BY status_id";

                    using (SqlDataAdapter da = new SqlDataAdapter(query, con))
                    {
                        DataTable dt = new DataTable();
                        da.Fill(dt);

                        dgvStatuses.Rows.Clear();

                        foreach (DataRow row in dt.Rows)
                        {
                            dgvStatuses.Rows.Add(
                                row["status_id"],
                                row["status_name"],
                                row["description"],
                                row["active_status"]
                            );
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        // Checks the typed values before saving.
        // excludeId = 0 when inserting, or the ID of the record being updated
        // (so a record is not reported as a duplicate of itself).
        private bool ValidateInputs(int excludeId)
        {
            if (!Validation.Required(txtStatusName, "Status name") ||
                !Validation.MaxLength(txtStatusName, 50, "Status name") ||
                !Validation.MaxLength(txtDescription, 255, "Description"))
                return false;

            try
            {
                if (Validation.ValueExists("Statuses", "status_id", "status_name",
                                           txtStatusName.Text.Trim(), excludeId))
                    return Validation.Fail(txtStatusName, "\"" + txtStatusName.Text.Trim() + "\" already exists.");
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
                return false;
            }

            return true;
        }

        private void btnInsert_Click(object? sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtStatusName.Text))
            {
                MessageBox.Show("Enter status name.");
                return;
            }

            if (!ValidateInputs(0))
                return;


            try
            {
                using (SqlConnection con = DBConnection.GetConnection())
                {
                    string query = @"
                        INSERT INTO Statuses
                        (status_name, description, is_active)
                        VALUES (@name, @description, @active)";

                    using (SqlCommand cmd = new SqlCommand(query, con))
                    {
                        cmd.Parameters.Add("@name", SqlDbType.VarChar, 50).Value =
                            txtStatusName.Text.Trim();

                        cmd.Parameters.Add("@description", SqlDbType.Text).Value =
                            string.IsNullOrWhiteSpace(txtDescription.Text)
                            ? DBNull.Value : txtDescription.Text.Trim();

                        cmd.Parameters.Add("@active", SqlDbType.Bit).Value =
                            cmbActive.Text != "Inactive";

                        con.Open();
                        cmd.ExecuteNonQuery();
                    }
                }

                MessageBox.Show("Status added successfully.");
                ClearFields();
                LoadStatuses();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        // Status names the program looks up by name (usp_AddComplaint uses Pending,
        // usp_AssignComplaint uses Assigned, the dashboard counts Pending and Resolved).
        private static readonly string[] ProtectedStatuses = { "Pending", "Assigned", "Resolved" };

        // Returns the status name if it is protected, otherwise null.
        private string? GetProtectedStatusName(int statusID)
        {
            try
            {
                using (SqlConnection con = DBConnection.GetConnection())
                using (SqlCommand cmd = new SqlCommand(
                    "SELECT status_name FROM Statuses WHERE status_id = @id", con))
                {
                    cmd.Parameters.Add("@id", SqlDbType.Int).Value = statusID;
                    con.Open();

                    string? name = cmd.ExecuteScalar()?.ToString();

                    foreach (string protectedStatus in ProtectedStatuses)
                    {
                        if (string.Equals(name, protectedStatus, StringComparison.OrdinalIgnoreCase))
                            return name;
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }

            return null;
        }

        private void btnView_Click(object? sender, EventArgs e)
        {
            LoadStatuses();
        }

        private void btnUpdate_Click(object? sender, EventArgs e)
        {
            if (!int.TryParse(txtStatusID.Text, out int statusID))
            {
                MessageBox.Show("Select a status first.");
                return;
            }

            if (string.IsNullOrWhiteSpace(txtStatusName.Text))
            {
                MessageBox.Show("Enter status name.");
                return;
            }

            string? protectedName = GetProtectedStatusName(statusID);

            if (protectedName != null &&
                (!string.Equals(txtStatusName.Text.Trim(), protectedName, StringComparison.OrdinalIgnoreCase) ||
                 cmbActive.Text == "Inactive"))
            {
                MessageBox.Show("\"" + protectedName + "\" is used by the program (new complaints, assignments " +
                                "and dashboard counts). It cannot be renamed or deactivated.");
                return;
            }

            if (!ValidateInputs(statusID))
                return;


            try
            {
                using (SqlConnection con = DBConnection.GetConnection())
                {
                    string query = @"
                        UPDATE Statuses
                        SET status_name = @name,
                            description = @description,
                            is_active = @active
                        WHERE status_id = @id";

                    using (SqlCommand cmd = new SqlCommand(query, con))
                    {
                        cmd.Parameters.Add("@id", SqlDbType.Int).Value = statusID;

                        cmd.Parameters.Add("@name", SqlDbType.VarChar, 50).Value =
                            txtStatusName.Text.Trim();

                        cmd.Parameters.Add("@description", SqlDbType.Text).Value =
                            string.IsNullOrWhiteSpace(txtDescription.Text)
                            ? DBNull.Value : txtDescription.Text.Trim();

                        cmd.Parameters.Add("@active", SqlDbType.Bit).Value =
                            cmbActive.Text != "Inactive";

                        con.Open();
                        if (cmd.ExecuteNonQuery() == 0)
                        {
                            MessageBox.Show("Record not found. Check the ID.");
                            return;
                        }
                    }
                }

                MessageBox.Show("Status updated successfully.");
                ClearFields();
                LoadStatuses();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void btnDelete_Click(object? sender, EventArgs e)
        {
            if (!int.TryParse(txtStatusID.Text, out int statusID))
            {
                MessageBox.Show("Select a status first.");
                return;
            }

            string? protectedName = GetProtectedStatusName(statusID);

            if (protectedName != null)
            {
                MessageBox.Show("\"" + protectedName + "\" is used by the program and cannot be deactivated.");
                return;
            }

            DialogResult result = MessageBox.Show(
                "Are you sure you want to deactivate this status?",
                "Confirm",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (result == DialogResult.Yes)
            {
                try
                {
                    using (SqlConnection con = DBConnection.GetConnection())
                    {
                        string query = @"
                            UPDATE Statuses
                            SET is_active = 0
                            WHERE status_id = @id";

                        using (SqlCommand cmd = new SqlCommand(query, con))
                        {
                            cmd.Parameters.Add("@id", SqlDbType.Int).Value = statusID;

                            con.Open();
                            if (cmd.ExecuteNonQuery() == 0)
                            {
                                MessageBox.Show("Record not found. Check the ID.");
                                return;
                            }
                        }
                    }

                    MessageBox.Show("Status deactivated successfully.");
                    ClearFields();
                    LoadStatuses();
                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.Message);
                }
            }
        }

        private void btnSearch_Click(object? sender, EventArgs e)
        {
            if (!int.TryParse(txtStatusID.Text, out int statusID))
            {
                MessageBox.Show("Enter a valid Status ID.");
                return;
            }

            try
            {
                using (SqlConnection con = DBConnection.GetConnection())
                {
                    string query = @"
                        SELECT status_id, status_name, description, is_active
                        FROM Statuses
                        WHERE status_id = @id";

                    using (SqlCommand cmd = new SqlCommand(query, con))
                    {
                        cmd.Parameters.Add("@id", SqlDbType.Int).Value = statusID;

                        con.Open();

                        using (SqlDataReader reader = cmd.ExecuteReader())
                        {
                            if (reader.Read())
                            {
                                txtStatusID.Text = reader["status_id"].ToString();
                                txtStatusName.Text = reader["status_name"].ToString();

                                txtDescription.Text =
                                    reader["description"] == DBNull.Value
                                    ? "" : reader["description"].ToString();

                                cmbActive.Text =
                                    Convert.ToBoolean(reader["is_active"])
                                    ? "Active" : "Inactive";
                            }
                            else
                            {
                                MessageBox.Show("Status not found.");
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

        private void dgvStatuses_CellClick(object? sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0)
                return;

            DataGridViewRow row = dgvStatuses.Rows[e.RowIndex];

            txtStatusID.Text = row.Cells[0].Value?.ToString();
            txtStatusName.Text = row.Cells[1].Value?.ToString();
            txtDescription.Text = row.Cells[2].Value?.ToString();
            cmbActive.Text = row.Cells[3].Value?.ToString();
        }

        private void btnClear_Click(object? sender, EventArgs e)
        {
            ClearFields();
        }

        private void ClearFields()
        {
            txtStatusID.Clear();
            txtStatusName.Clear();
            txtDescription.Clear();
            cmbActive.SelectedIndex = -1;
        }
    }
}
