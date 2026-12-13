
using System;
using System.Data;
using System.Windows.Forms;
using Microsoft.Data.SqlClient;
using Complaint_Management_System;

namespace COMPLAINT_MANAGEMENT_SYSTEM
{
    public partial class StaffForm : Form
    {
        public StaffForm()
        {
            InitializeComponent();

            // Logout closes this window and returns to the Login form.
            LogoutHelper.AddLogoutButton(this);

            // Limit typing to the size of the database columns.
            txtStaffID.MaxLength = 10;
            txtDepartment.MaxLength = 100;
            txtPosition.MaxLength = 100;
            Validation.PrepareGrid(dgvStaff);

            cmbActive.Items.Clear();
            cmbActive.Items.Add("Active");
            cmbActive.Items.Add("Inactive");

            // Editable so an ID can be typed and searched.
            txtStaffID.ReadOnly = false;

            btnInsert.Click += btnInsert_Click;
            btnView.Click += btnView_Click;
            btnUpdate.Click += btnUpdate_Click;
            btnDelete.Click += btnDelete_Click;
            btnSearch.Click += btnSearch_Click;
            btnClear.Click += btnClear_Click;
            dgvStaff.CellClick += dgvStaff_CellClick;

            LoadUsers();
            LoadStaff();
        }

        private void LoadUsers()
        {
            try
            {
                using (SqlConnection con = DBConnection.GetConnection())
                {
                    string query = @"
                        SELECT user_id, full_name
                        FROM Users
                        WHERE role = 'Staff'
                        AND is_active = 1
                        AND user_id NOT IN
                        (SELECT user_id FROM Staff
                         WHERE staff_id <> @StaffID)";

                    using (SqlCommand cmd = new SqlCommand(query, con))
                    {
                        int staffID = -1;

                        if (int.TryParse(txtStaffID.Text, out int id))
                            staffID = id;

                        cmd.Parameters.Add("@StaffID", SqlDbType.Int).Value = staffID;

                        DataTable dt = new DataTable();
                        con.Open();

                        using (SqlDataAdapter da = new SqlDataAdapter(cmd))
                        {
                            da.Fill(dt);
                        }

                        cmbUser.DataSource = dt;
                        cmbUser.DisplayMember = "full_name";
                        cmbUser.ValueMember = "user_id";
                        cmbUser.SelectedIndex = -1;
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
                        SELECT
                            s.staff_id,
                            u.full_name,
                            s.department,
                            s.position,
                            CASE WHEN s.is_active = 1
                                THEN 'Active' ELSE 'Inactive' END AS active_status,
                            s.created_at
                        FROM Staff s
                        INNER JOIN Users u ON s.user_id = u.user_id
                        ORDER BY s.staff_id";

                    using (SqlDataAdapter da = new SqlDataAdapter(query, con))
                    {
                        DataTable dt = new DataTable();
                        da.Fill(dt);

                        dgvStaff.Rows.Clear();

                        foreach (DataRow row in dt.Rows)
                        {
                            dgvStaff.Rows.Add(
                                row["staff_id"],
                                row["full_name"],
                                row["department"],
                                row["position"],
                                row["active_status"],
                                row["created_at"] == DBNull.Value
                                    ? ""
                                    : Convert.ToDateTime(row["created_at"]).ToString()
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

        private void btnInsert_Click(object sender, EventArgs e)
        {
            if (!string.IsNullOrWhiteSpace(txtStaffID.Text))
            {
                MessageBox.Show("A staff record is selected. Press Clear before adding a new one.");
                return;
            }

            if (cmbUser.SelectedValue == null)
            {
                MessageBox.Show("Please select a user.");
                return;
            }

            if (!Validation.MaxLength(txtDepartment, 100, "Department") ||
                !Validation.MaxLength(txtPosition, 100, "Position"))
                return;

            try
            {
                using (SqlConnection con = DBConnection.GetConnection())
                {
                    // One Staff record per user (checked here too, not only in the list).
                    string query = @"
                        IF EXISTS (SELECT 1 FROM Staff WHERE user_id = @user_id)
                        BEGIN
                            RAISERROR('This user already has a Staff record. Select it in the table and update it instead.', 16, 1);
                            RETURN;
                        END

                        INSERT INTO Staff
                        (user_id, department, position, is_active, created_at)
                        VALUES
                        (@user_id, @department, @position, @is_active, GETDATE())";

                    using (SqlCommand cmd = new SqlCommand(query, con))
                    {
                        cmd.Parameters.AddWithValue("@user_id", cmbUser.SelectedValue);
                        cmd.Parameters.AddWithValue("@department",
                            string.IsNullOrWhiteSpace(txtDepartment.Text)
                                ? DBNull.Value : txtDepartment.Text.Trim());
                        cmd.Parameters.AddWithValue("@position",
                            string.IsNullOrWhiteSpace(txtPosition.Text)
                                ? DBNull.Value : txtPosition.Text.Trim());
                        cmd.Parameters.AddWithValue("@is_active",
                            cmbActive.Text != "Inactive");

                        con.Open();
                        cmd.ExecuteNonQuery();
                    }
                }

                MessageBox.Show("Staff record inserted successfully.");
                ClearFields();
                LoadStaff();
                LoadUsers();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void btnView_Click(object sender, EventArgs e)
        {
            LoadStaff();
        }

        private void btnUpdate_Click(object sender, EventArgs e)
        {
            if (!int.TryParse(txtStaffID.Text, out int staffID))
            {
                MessageBox.Show("Please select a staff record.");
                return;
            }

            if (cmbUser.SelectedValue == null)
            {
                MessageBox.Show("Please select a user.");
                return;
            }

            if (!Validation.MaxLength(txtDepartment, 100, "Department") ||
                !Validation.MaxLength(txtPosition, 100, "Position"))
                return;

            try
            {
                using (SqlConnection con = DBConnection.GetConnection())
                {
                    string query = @"
                        UPDATE Staff
                        SET user_id = @user_id,
                            department = @department,
                            position = @position,
                            is_active = @is_active
                        WHERE staff_id = @staff_id";

                    using (SqlCommand cmd = new SqlCommand(query, con))
                    {
                        cmd.Parameters.Add("@staff_id", SqlDbType.Int).Value = staffID;
                        cmd.Parameters.AddWithValue("@user_id", cmbUser.SelectedValue);
                        cmd.Parameters.AddWithValue("@department",
                            string.IsNullOrWhiteSpace(txtDepartment.Text)
                                ? DBNull.Value : txtDepartment.Text.Trim());
                        cmd.Parameters.AddWithValue("@position",
                            string.IsNullOrWhiteSpace(txtPosition.Text)
                                ? DBNull.Value : txtPosition.Text.Trim());
                        cmd.Parameters.AddWithValue("@is_active",
                            cmbActive.Text != "Inactive");

                        con.Open();
                        if (cmd.ExecuteNonQuery() == 0)
                        {
                            MessageBox.Show("Record not found. Check the ID.");
                            return;
                        }
                    }
                }

                MessageBox.Show("Staff record updated successfully.");
                ClearFields();
                LoadStaff();
                LoadUsers();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (!int.TryParse(txtStaffID.Text, out int staffID))
            {
                MessageBox.Show("Please select a staff record.");
                return;
            }

            int activeAssignments = 0;

            try
            {
                using (SqlConnection con = DBConnection.GetConnection())
                using (SqlCommand cmd = new SqlCommand(
                    "SELECT COUNT(*) FROM Assignments WHERE staff_id = @id AND is_active = 1", con))
                {
                    cmd.Parameters.Add("@id", SqlDbType.Int).Value = staffID;
                    con.Open();
                    activeAssignments = Convert.ToInt32(cmd.ExecuteScalar());
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
                return;
            }

            string warning = activeAssignments > 0
                ? "This staff member still has " + activeAssignments + " active assignment(s). " +
                  "Their unfinished complaints will go back to Pending so they can be " +
                  "assigned to someone else (trigger trg_Staff_AfterUpdate_ReleaseWork).\n\n"
                : "";

            DialogResult result = MessageBox.Show(
                warning + "Are you sure you want to deactivate this staff record?",
                "Confirm Deactivation",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (result == DialogResult.Yes)
            {
                try
                {
                    using (SqlConnection con = DBConnection.GetConnection())
                    {
                        string query = @"
                            UPDATE Staff
                            SET is_active = 0
                            WHERE staff_id = @staff_id";

                        using (SqlCommand cmd = new SqlCommand(query, con))
                        {
                            cmd.Parameters.Add("@staff_id", SqlDbType.Int).Value = staffID;

                            con.Open();
                            if (cmd.ExecuteNonQuery() == 0)
                            {
                                MessageBox.Show("Record not found. Check the ID.");
                                return;
                            }
                        }
                    }

                    MessageBox.Show("Staff record deactivated successfully.");
                    ClearFields();
                    LoadStaff();
                    LoadUsers();
                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.Message);
                }
            }
        }

        private void btnSearch_Click(object sender, EventArgs e)
        {
            if (!int.TryParse(txtStaffID.Text, out int staffID))
            {
                MessageBox.Show("Please enter a valid Staff ID.");
                return;
            }

            try
            {
                using (SqlConnection con = DBConnection.GetConnection())
                {
                    string query = @"
                        SELECT
                            s.staff_id,
                            u.full_name,
                            s.department,
                            s.position,
                            s.is_active
                        FROM Staff s
                        INNER JOIN Users u ON s.user_id = u.user_id
                        WHERE s.staff_id = @staff_id";

                    using (SqlCommand cmd = new SqlCommand(query, con))
                    {
                        cmd.Parameters.AddWithValue("@staff_id", staffID);

                        con.Open();

                        using (SqlDataReader reader = cmd.ExecuteReader())
                        {
                            if (reader.Read())
                            {
                                txtStaffID.Text = reader["staff_id"].ToString();
                                txtDepartment.Text = reader["department"] == DBNull.Value
                                    ? "" : reader["department"].ToString();
                                txtPosition.Text = reader["position"] == DBNull.Value
                                    ? "" : reader["position"].ToString();

                                LoadUsers();

                                cmbUser.SelectedValue = GetUserID(staffID);

                                cmbActive.Text = Convert.ToBoolean(reader["is_active"])
                                    ? "Active" : "Inactive";
                            }
                            else
                            {
                                MessageBox.Show("Staff record not found.");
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

        private int GetUserID(int staffID)
        {
            using (SqlConnection con = DBConnection.GetConnection())
            {
                string query = "SELECT user_id FROM Staff WHERE staff_id = @staff_id";

                using (SqlCommand cmd = new SqlCommand(query, con))
                {
                    cmd.Parameters.AddWithValue("@staff_id", staffID);
                    con.Open();

                    return Convert.ToInt32(cmd.ExecuteScalar());
                }
            }
        }

        private void dgvStaff_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0)
                return;

            DataGridViewRow row = dgvStaff.Rows[e.RowIndex];

            txtStaffID.Text = row.Cells[0].Value?.ToString();
            txtDepartment.Text = row.Cells[2].Value?.ToString();
            txtPosition.Text = row.Cells[3].Value?.ToString();
            cmbActive.Text = row.Cells[4].Value?.ToString();

            LoadUsers();

            try
            {
                if (int.TryParse(txtStaffID.Text, out int staffID))
                    cmbUser.SelectedValue = GetUserID(staffID);
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            ClearFields();
        }

        private void ClearFields()
        {
            txtStaffID.Clear();
            txtDepartment.Clear();
            txtPosition.Clear();
            cmbUser.SelectedIndex = -1;
            cmbActive.SelectedIndex = -1;

            LoadUsers();
        }
    }
}
