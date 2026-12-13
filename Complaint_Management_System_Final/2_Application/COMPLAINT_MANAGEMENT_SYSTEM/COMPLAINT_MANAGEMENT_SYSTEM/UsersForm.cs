
using Complaint_Management_System;
using Microsoft.Data.SqlClient;
using System;
using System.Data;
using System.Windows.Forms;

namespace COMPLAINT_MANAGEMENT_SYSTEM
{
    public partial class UsersForm : Form
    {
        private int selectedUserId = 0;

        // Values of the selected user when it was clicked, used to detect changes.
        private string selectedUsername = "";
        private string selectedRole = "";

        // The admin who is logged in (an admin must not deactivate their own account).
        private readonly int currentUserId;

        public UsersForm(int currentUserId)
        {
            InitializeComponent();

            // Logout closes this window and returns to the Login form.
            LogoutHelper.AddLogoutButton(this);

            this.currentUserId = currentUserId;

            // Hide the password while typing, and limit typing to the column sizes.
            txtPassword.UseSystemPasswordChar = true;
            txtUsername.MaxLength = 50;
            txtPassword.MaxLength = 100;
            txtFullName.MaxLength = 100;
            txtEmail.MaxLength = 100;
            txtContactNo.MaxLength = 20;
            Validation.PrepareGrid(dgvUsers);

            btnInsert.Click += btnInsert_Click;
            btnView.Click += btnView_Click;
            btnUpdate.Click += btnUpdate_Click;
            btnDelete.Click += btnDelete_Click;
            btnSearch.Click += btnSearch_Click;
            btnClear.Click += btnClear_Click;
            dgvUsers.CellClick += dgvUsers_CellClick;

            cmbRole.Items.Clear();
            cmbRole.Items.AddRange(new object[] { "Admin", "Customer", "Staff" });

            cmbActive.Items.Clear();
            cmbActive.Items.AddRange(new object[] { "Active", "Inactive" });

            dgvUsers.Columns["colUserID"].DataPropertyName = "user_id";
            dgvUsers.Columns["colUsername"].DataPropertyName = "username";
            dgvUsers.Columns["colFullName"].DataPropertyName = "full_name";
            dgvUsers.Columns["colEmail"].DataPropertyName = "email";
            dgvUsers.Columns["colContactNo"].DataPropertyName = "contact_no";
            dgvUsers.Columns["colRole"].DataPropertyName = "role";
            dgvUsers.Columns["colActive"].DataPropertyName = "active_status";
            dgvUsers.Columns["colCreatedAt"].DataPropertyName = "created_at";

            LoadUsers();
        }

        private void LoadUsers()
        {
            try
            {
                using (SqlConnection con = DBConnection.GetConnection())
                {
                    string query = @"SELECT user_id, username, full_name, email,
                                     contact_no, role,
                                     CASE WHEN is_active = 1 THEN 'Active'
                                     ELSE 'Inactive' END AS active_status,
                                     created_at
                                     FROM Users
                                     ORDER BY user_id";

                    using (SqlDataAdapter da = new SqlDataAdapter(query, con))
                    {
                        DataTable dt = new DataTable();
                        da.Fill(dt);
                        dgvUsers.DataSource = dt;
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
            if (string.IsNullOrWhiteSpace(txtUsername.Text) ||
                string.IsNullOrWhiteSpace(txtPassword.Text) ||
                string.IsNullOrWhiteSpace(txtFullName.Text) ||
                cmbRole.SelectedIndex == -1)
            {
                MessageBox.Show("Please enter username, password, full name and role.");
                return;
            }

            if (txtUsername.Text.Trim().Length > 50 ||
                txtPassword.Text.Length > 100 ||
                txtFullName.Text.Trim().Length > 100 ||
                txtEmail.Text.Trim().Length > 100 ||
                txtContactNo.Text.Trim().Length > 20)
            {
                MessageBox.Show("One or more fields exceed the allowed length.");
                return;
            }

            if (selectedUserId != 0)
            {
                MessageBox.Show("A user from the table is selected. Press Clear before adding a new user.");
                return;
            }

            if (txtUsername.Text.Trim().Contains(' '))
            {
                Validation.Fail(txtUsername, "Username cannot contain spaces.");
                return;
            }

            if (txtPassword.Text.Length < 4)
            {
                Validation.Fail(txtPassword, "Password must be at least 4 characters.");
                return;
            }

            if (!Validation.OptionalEmail(txtEmail) || !Validation.OptionalPhone(txtContactNo))
                return;

            try
            {
                using (SqlConnection con = DBConnection.GetConnection())
                using (SqlCommand cmd = new SqlCommand("usp_AddUser", con))
                {
                    cmd.CommandType = CommandType.StoredProcedure;

                    cmd.Parameters.Add("@username", SqlDbType.VarChar, 50).Value =
                        txtUsername.Text.Trim();

                    cmd.Parameters.Add("@password", SqlDbType.VarChar, 100).Value =
                        txtPassword.Text;

                    cmd.Parameters.Add("@full_name", SqlDbType.VarChar, 100).Value =
                        txtFullName.Text.Trim();

                    cmd.Parameters.Add("@email", SqlDbType.VarChar, 100).Value =
                        string.IsNullOrWhiteSpace(txtEmail.Text)
                        ? DBNull.Value : txtEmail.Text.Trim();

                    cmd.Parameters.Add("@contact_no", SqlDbType.VarChar, 20).Value =
                        string.IsNullOrWhiteSpace(txtContactNo.Text)
                        ? DBNull.Value : txtContactNo.Text.Trim();

                    cmd.Parameters.Add("@role", SqlDbType.VarChar, 20).Value =
                        cmbRole.Text;

                    con.Open();
                    cmd.ExecuteNonQuery();

                    MessageBox.Show(cmbRole.Text == "Staff"
                        ? "User added successfully.\n\nNext, add this user on the Staff screen " +
                          "so complaints can be assigned to them."
                        : "User added successfully.");

                    LoadUsers();
                    ClearFields();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void btnView_Click(object? sender, EventArgs e)
        {
            LoadUsers();
        }

        private void btnUpdate_Click(object? sender, EventArgs e)
        {
            if (selectedUserId == 0)
            {
                MessageBox.Show("Please select a user from the table.");
                return;
            }

            if (string.IsNullOrWhiteSpace(txtFullName.Text) ||
                cmbRole.SelectedIndex == -1 ||
                cmbActive.SelectedIndex == -1)
            {
                MessageBox.Show("Please enter full name, role and account status.");
                return;
            }

            if (selectedUserId == currentUserId &&
                (cmbActive.Text != "Active" || cmbRole.Text != "Admin"))
            {
                MessageBox.Show("You cannot deactivate your own account or remove your own Admin role.");
                return;
            }

            if (txtPassword.Text.Length > 100)
            {
                MessageBox.Show("Password cannot be longer than 100 characters.");
                return;
            }

            // usp_UpdateUser does not change usernames (they are used to log in).
            if (!string.Equals(txtUsername.Text.Trim(), selectedUsername, StringComparison.Ordinal))
            {
                Validation.Fail(txtUsername, "Username cannot be changed. Put back \"" + selectedUsername +
                                "\" or press Clear to add a new user.");
                return;
            }

            if (txtPassword.Text.Length > 0 && txtPassword.Text.Length < 4)
            {
                Validation.Fail(txtPassword, "New password must be at least 4 characters (leave empty to keep the current one).");
                return;
            }

            if (!Validation.OptionalEmail(txtEmail) || !Validation.OptionalPhone(txtContactNo))
                return;

            // A user with an active Staff record must stay "Staff",
            // otherwise they keep appearing as staff but can no longer use staff screens.
            if (selectedRole == "Staff" && cmbRole.Text != "Staff")
            {
                try
                {
                    using (SqlConnection con = DBConnection.GetConnection())
                    using (SqlCommand cmd = new SqlCommand(
                        "SELECT COUNT(*) FROM Staff WHERE user_id = @id AND is_active = 1", con))
                    {
                        cmd.Parameters.Add("@id", SqlDbType.Int).Value = selectedUserId;
                        con.Open();

                        if (Convert.ToInt32(cmd.ExecuteScalar()) > 0)
                        {
                            MessageBox.Show("This user has an active Staff record. Deactivate it on the " +
                                            "Staff screen first, then change the role.");
                            return;
                        }
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.Message);
                    return;
                }
            }

            bool becameStaff = selectedRole != "Staff" && cmbRole.Text == "Staff";

            try
            {
                using (SqlConnection con = DBConnection.GetConnection())
                {
                    con.Open();

                    using (SqlTransaction transaction = con.BeginTransaction())
                    {
                        try
                        {
                            using (SqlCommand cmd = new SqlCommand(
                                "usp_UpdateUser", con, transaction))
                            {
                                cmd.CommandType = CommandType.StoredProcedure;

                                cmd.Parameters.Add("@user_id", SqlDbType.Int).Value =
                                    selectedUserId;

                                cmd.Parameters.Add("@full_name", SqlDbType.VarChar, 100).Value =
                                    txtFullName.Text.Trim();

                                cmd.Parameters.Add("@email", SqlDbType.VarChar, 100).Value =
                                    string.IsNullOrWhiteSpace(txtEmail.Text)
                                    ? DBNull.Value : txtEmail.Text.Trim();

                                cmd.Parameters.Add("@contact_no", SqlDbType.VarChar, 20).Value =
                                    string.IsNullOrWhiteSpace(txtContactNo.Text)
                                    ? DBNull.Value : txtContactNo.Text.Trim();

                                cmd.Parameters.Add("@role", SqlDbType.VarChar, 20).Value =
                                    cmbRole.Text;

                                cmd.ExecuteNonQuery();
                            }

                            using (SqlCommand cmd = new SqlCommand(
                                "UPDATE Users SET is_active = @active WHERE user_id = @id",
                                con, transaction))
                            {
                                cmd.Parameters.Add("@active", SqlDbType.Bit).Value =
                                    cmbActive.Text == "Active";

                                cmd.Parameters.Add("@id", SqlDbType.Int).Value =
                                    selectedUserId;

                                cmd.ExecuteNonQuery();
                            }

                            // Leave the password box empty to keep the current password.
                            if (!string.IsNullOrWhiteSpace(txtPassword.Text))
                            {
                                using (SqlCommand cmd = new SqlCommand(
                                    "UPDATE Users SET password = @password WHERE user_id = @id",
                                    con, transaction))
                                {
                                    cmd.Parameters.Add("@password", SqlDbType.VarChar, 100).Value =
                                        txtPassword.Text;

                                    cmd.Parameters.Add("@id", SqlDbType.Int).Value =
                                        selectedUserId;

                                    cmd.ExecuteNonQuery();
                                }
                            }

                            transaction.Commit();
                        }
                        catch
                        {
                            transaction.Rollback();
                            throw;
                        }
                    }
                }

                MessageBox.Show(becameStaff
                    ? "User updated successfully.\n\nThis user is now Staff: add them on the Staff " +
                      "screen so complaints can be assigned to them."
                    : "User updated successfully.");

                LoadUsers();
                ClearFields();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void btnDelete_Click(object? sender, EventArgs e)
        {
            if (selectedUserId == 0)
            {
                MessageBox.Show("Please select a user from the table.");
                return;
            }

            if (selectedUserId == currentUserId)
            {
                MessageBox.Show("You cannot deactivate your own account.");
                return;
            }

            DialogResult result = MessageBox.Show(
                "Are you sure you want to deactivate this user?",
                "Confirm Deactivation",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (result != DialogResult.Yes)
                return;

            try
            {
                using (SqlConnection con = DBConnection.GetConnection())
                using (SqlCommand cmd = new SqlCommand("usp_DeactivateUser", con))
                {
                    cmd.CommandType = CommandType.StoredProcedure;

                    cmd.Parameters.Add("@user_id", SqlDbType.Int).Value =
                        selectedUserId;

                    con.Open();
                    cmd.ExecuteNonQuery();

                    MessageBox.Show("User deactivated successfully.");

                    LoadUsers();
                    ClearFields();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void btnSearch_Click(object? sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtUsername.Text))
            {
                MessageBox.Show("Enter a username to search.");
                return;
            }

            try
            {
                using (SqlConnection con = DBConnection.GetConnection())
                {
                    string query = @"SELECT user_id, username, full_name, email,
                                     contact_no, role,
                                     CASE WHEN is_active = 1 THEN 'Active'
                                     ELSE 'Inactive' END AS active_status,
                                     created_at
                                     FROM Users
                                     WHERE username LIKE @search
                                     ORDER BY user_id";

                    using (SqlCommand cmd = new SqlCommand(query, con))
                    {
                        cmd.Parameters.Add("@search", SqlDbType.VarChar, 50).Value =
                            "%" + txtUsername.Text.Trim() + "%";

                        using (SqlDataAdapter da = new SqlDataAdapter(cmd))
                        {
                            DataTable dt = new DataTable();
                            da.Fill(dt);
                            dgvUsers.DataSource = dt;
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void dgvUsers_CellClick(object? sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0)
                return;

            DataGridViewRow row = dgvUsers.Rows[e.RowIndex];

            if (!int.TryParse(row.Cells["colUserID"].Value?.ToString(), out selectedUserId))
                return;

            selectedUsername = row.Cells["colUsername"].Value?.ToString() ?? "";
            selectedRole = row.Cells["colRole"].Value?.ToString() ?? "";

            txtUsername.Text = row.Cells["colUsername"].Value?.ToString() ?? "";
            txtFullName.Text = row.Cells["colFullName"].Value?.ToString() ?? "";
            txtEmail.Text = row.Cells["colEmail"].Value?.ToString() ?? "";
            txtContactNo.Text = row.Cells["colContactNo"].Value?.ToString() ?? "";

            cmbRole.Text = row.Cells["colRole"].Value?.ToString() ?? "";
            cmbActive.Text = row.Cells["colActive"].Value?.ToString() ?? "";

            txtPassword.Clear();
        }

        private void btnClear_Click(object? sender, EventArgs e)
        {
            ClearFields();
        }

        private void ClearFields()
        {
            selectedUserId = 0;
            selectedUsername = "";
            selectedRole = "";

            txtUsername.Clear();
            txtPassword.Clear();
            txtFullName.Clear();
            txtEmail.Clear();
            txtContactNo.Clear();

            cmbRole.SelectedIndex = -1;
            cmbActive.SelectedIndex = -1;

            dgvUsers.ClearSelection();
            txtUsername.Focus();
        }
    }
}
