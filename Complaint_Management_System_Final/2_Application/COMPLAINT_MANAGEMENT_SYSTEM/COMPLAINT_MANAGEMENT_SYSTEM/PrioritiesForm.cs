
using System;
using System.Data;
using System.Windows.Forms;
using Microsoft.Data.SqlClient;
using Complaint_Management_System;

namespace COMPLAINT_MANAGEMENT_SYSTEM
{
    public partial class PrioritiesForm : Form
    {
        public PrioritiesForm()
        {
            InitializeComponent();

            // Logout closes this window and returns to the Login form.
            LogoutHelper.AddLogoutButton(this);

            // Limit typing to the size of the database columns.
            txtPriorityID.MaxLength = 10;
            txtPriorityName.MaxLength = 50;
            txtDescription.MaxLength = 255;
            txtLevel.MaxLength = 3;
            Validation.PrepareGrid(dgvPriorities);

            cmbActive.Items.Clear();
            cmbActive.Items.Add("Active");
            cmbActive.Items.Add("Inactive");

            // Editable so an ID can be typed and searched.
            txtPriorityID.ReadOnly = false;

            btnInsert.Click += btnInsert_Click;
            btnView.Click += btnView_Click;
            btnUpdate.Click += btnUpdate_Click;
            btnDelete.Click += btnDelete_Click;
            btnSearch.Click += btnSearch_Click;
            btnClear.Click += btnClear_Click;
            dgvPriorities.CellClick += dgvPriorities_CellClick;

            LoadPriorities();
        }

        private void LoadPriorities()
        {
            try
            {
                using (SqlConnection con = DBConnection.GetConnection())
                {
                    string query = @"
                        SELECT priority_id, priority_name, level, description,
                        CASE WHEN is_active = 1 THEN 'Active'
                        ELSE 'Inactive' END AS active_status
                        FROM Priorities
                        ORDER BY priority_id";

                    using (SqlDataAdapter da = new SqlDataAdapter(query, con))
                    {
                        DataTable dt = new DataTable();
                        da.Fill(dt);

                        dgvPriorities.Rows.Clear();

                        foreach (DataRow row in dt.Rows)
                        {
                            dgvPriorities.Rows.Add(
                                row["priority_id"],
                                row["priority_name"],
                                row["level"],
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
            if (!Validation.Required(txtPriorityName, "Priority name") ||
                !Validation.MaxLength(txtPriorityName, 50, "Priority name") ||
                !Validation.MaxLength(txtDescription, 255, "Description"))
                return false;

            try
            {
                if (Validation.ValueExists("Priorities", "priority_id", "priority_name",
                                           txtPriorityName.Text.Trim(), excludeId))
                    return Validation.Fail(txtPriorityName, "\"" + txtPriorityName.Text.Trim() + "\" already exists.");

                if (!int.TryParse(txtLevel.Text.Trim(), out int level) || level < 1 || level > 100)
                    return Validation.Fail(txtLevel, "Priority level must be a whole number from 1 to 100.");

                if (Validation.ValueExists("Priorities", "priority_id", "level", level, excludeId))
                    return Validation.Fail(txtLevel, "Another priority already uses level " + level + ".");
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
            if (string.IsNullOrWhiteSpace(txtPriorityName.Text))
            {
                MessageBox.Show("Enter priority name.");
                return;
            }

            if (!int.TryParse(txtLevel.Text, out int level))
            {
                MessageBox.Show("Enter a valid priority level.");
                return;
            }

            if (!ValidateInputs(0))
                return;


            try
            {
                using (SqlConnection con = DBConnection.GetConnection())
                {
                    string query = @"
                        INSERT INTO Priorities
                        (priority_name, level, description, is_active)
                        VALUES (@name, @level, @description, @active)";

                    using (SqlCommand cmd = new SqlCommand(query, con))
                    {
                        cmd.Parameters.Add("@name", SqlDbType.VarChar, 50).Value =
                            txtPriorityName.Text.Trim();

                        cmd.Parameters.Add("@level", SqlDbType.Int).Value = level;

                        cmd.Parameters.Add("@description", SqlDbType.Text).Value =
                            string.IsNullOrWhiteSpace(txtDescription.Text)
                            ? DBNull.Value : txtDescription.Text.Trim();

                        cmd.Parameters.Add("@active", SqlDbType.Bit).Value =
                            cmbActive.Text != "Inactive";

                        con.Open();
                        cmd.ExecuteNonQuery();
                    }
                }

                MessageBox.Show("Priority added successfully.");
                ClearFields();
                LoadPriorities();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void btnView_Click(object? sender, EventArgs e)
        {
            LoadPriorities();
        }

        private void btnUpdate_Click(object? sender, EventArgs e)
        {
            if (!int.TryParse(txtPriorityID.Text, out int priorityID))
            {
                MessageBox.Show("Select a priority first.");
                return;
            }

            if (string.IsNullOrWhiteSpace(txtPriorityName.Text))
            {
                MessageBox.Show("Enter priority name.");
                return;
            }

            if (!int.TryParse(txtLevel.Text, out int level))
            {
                MessageBox.Show("Enter a valid priority level.");
                return;
            }

            if (!ValidateInputs(priorityID))
                return;


            try
            {
                using (SqlConnection con = DBConnection.GetConnection())
                {
                    string query = @"
                        UPDATE Priorities
                        SET priority_name = @name,
                            level = @level,
                            description = @description,
                            is_active = @active
                        WHERE priority_id = @id";

                    using (SqlCommand cmd = new SqlCommand(query, con))
                    {
                        cmd.Parameters.Add("@id", SqlDbType.Int).Value = priorityID;

                        cmd.Parameters.Add("@name", SqlDbType.VarChar, 50).Value =
                            txtPriorityName.Text.Trim();

                        cmd.Parameters.Add("@level", SqlDbType.Int).Value = level;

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

                MessageBox.Show("Priority updated successfully.");
                ClearFields();
                LoadPriorities();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void btnDelete_Click(object? sender, EventArgs e)
        {
            if (!int.TryParse(txtPriorityID.Text, out int priorityID))
            {
                MessageBox.Show("Select a priority first.");
                return;
            }

            DialogResult result = MessageBox.Show(
                "Are you sure you want to deactivate this priority?",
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
                            UPDATE Priorities
                            SET is_active = 0
                            WHERE priority_id = @id";

                        using (SqlCommand cmd = new SqlCommand(query, con))
                        {
                            cmd.Parameters.Add("@id", SqlDbType.Int).Value = priorityID;

                            con.Open();
                            if (cmd.ExecuteNonQuery() == 0)
                            {
                                MessageBox.Show("Record not found. Check the ID.");
                                return;
                            }
                        }
                    }

                    MessageBox.Show("Priority deactivated successfully.");
                    ClearFields();
                    LoadPriorities();
                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.Message);
                }
            }
        }

        private void btnSearch_Click(object? sender, EventArgs e)
        {
            if (!int.TryParse(txtPriorityID.Text, out int priorityID))
            {
                MessageBox.Show("Enter a valid Priority ID.");
                return;
            }

            try
            {
                using (SqlConnection con = DBConnection.GetConnection())
                {
                    string query = @"
                        SELECT priority_id, priority_name, level,
                               description, is_active
                        FROM Priorities
                        WHERE priority_id = @id";

                    using (SqlCommand cmd = new SqlCommand(query, con))
                    {
                        cmd.Parameters.Add("@id", SqlDbType.Int).Value = priorityID;

                        con.Open();

                        using (SqlDataReader reader = cmd.ExecuteReader())
                        {
                            if (reader.Read())
                            {
                                txtPriorityID.Text = reader["priority_id"].ToString();
                                txtPriorityName.Text = reader["priority_name"].ToString();
                                txtLevel.Text = reader["level"].ToString();

                                txtDescription.Text =
                                    reader["description"] == DBNull.Value
                                    ? "" : reader["description"].ToString();

                                cmbActive.Text =
                                    Convert.ToBoolean(reader["is_active"])
                                    ? "Active" : "Inactive";
                            }
                            else
                            {
                                MessageBox.Show("Priority not found.");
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

        private void dgvPriorities_CellClick(object? sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0)
                return;

            DataGridViewRow row = dgvPriorities.Rows[e.RowIndex];

            txtPriorityID.Text = row.Cells[0].Value?.ToString();
            txtPriorityName.Text = row.Cells[1].Value?.ToString();
            txtLevel.Text = row.Cells[2].Value?.ToString();
            txtDescription.Text = row.Cells[3].Value?.ToString();
            cmbActive.Text = row.Cells[4].Value?.ToString();
        }

        private void btnClear_Click(object? sender, EventArgs e)
        {
            ClearFields();
        }

        private void ClearFields()
        {
            txtPriorityID.Clear();
            txtPriorityName.Clear();
            txtLevel.Clear();
            txtDescription.Clear();
            cmbActive.SelectedIndex = -1;
        }
    }
}
