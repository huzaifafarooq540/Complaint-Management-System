
using System;
using System.Data;
using System.Windows.Forms;
using Microsoft.Data.SqlClient;
using Complaint_Management_System;

namespace COMPLAINT_MANAGEMENT_SYSTEM
{
    public partial class LoginForm : Form
    {
        public LoginForm()
        {
            InitializeComponent();

            txtPassword.UseSystemPasswordChar = true;
            txtUsername.MaxLength = 50;
            txtPassword.MaxLength = 100;

            // Pressing Enter logs in.
            this.AcceptButton = btnLogin;

            btnLogin.Click += btnLogin_Click;
            btnClear.Click += btnClear_Click;
            // btnSignUp.Click is already connected in LoginForm.Designer.cs.
            // Connecting it here as well opened the registration window twice.
        }

        private void btnLogin_Click(object? sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtUsername.Text) ||
                string.IsNullOrWhiteSpace(txtPassword.Text))
            {
                MessageBox.Show("Please enter username and password.");
                return;
            }

            try
            {
                using (SqlConnection con = DBConnection.GetConnection())
                {
                    using (SqlCommand cmd = new SqlCommand("usp_LoginUser", con))
                    {
                        cmd.CommandType = CommandType.StoredProcedure;

                        cmd.Parameters.Add("@username", SqlDbType.VarChar, 50).Value =
                            txtUsername.Text.Trim();

                        cmd.Parameters.Add("@password", SqlDbType.VarChar, 100).Value =
                            txtPassword.Text;

                        con.Open();

                        using (SqlDataReader reader = cmd.ExecuteReader())
                        {
                            if (reader.Read())
                            {
                                int userIdOrdinal = reader.GetOrdinal("user_id");

                                if (reader.IsDBNull(userIdOrdinal))
                                {
                                    string message = reader["Message"].ToString()
                                        ?? "Invalid username or password.";

                                    MessageBox.Show(message);
                                    return;
                                }

                                int loggedInUserId =
                                    Convert.ToInt32(reader["user_id"]);

                                string loggedInUserRole =
                                    reader["role"].ToString()!;

                                reader.Close();

                                string role = loggedInUserRole.Trim().ToLower();

                                if (role != "admin" && role != "staff" && role != "customer")
                                {
                                    MessageBox.Show("This account has an invalid role. Contact the administrator.");
                                    return;
                                }

                                txtPassword.Clear();

                                DashboardForm dashboard = new DashboardForm(
                                    loggedInUserId,
                                    loggedInUserRole
                                );

                                dashboard.FormClosed += (s, args) =>
                                {
                                    if (dashboard.LoggedOut)
                                    {
                                        // Logout: show the login screen again.
                                        txtUsername.Clear();
                                        txtPassword.Clear();
                                        this.Show();
                                        txtUsername.Focus();
                                    }
                                    else
                                    {
                                        // Dashboard closed with the X button: exit the program.
                                        this.Close();
                                    }
                                };

                                dashboard.Show();
                                this.Hide();
                            }
                            else
                            {
                                MessageBox.Show("Invalid username or password.");
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Login Failed",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);

                // Wrong password: clear it so the user can type it again.
                txtPassword.Clear();
                txtPassword.Focus();
            }
        }

        private void btnClear_Click(object? sender, EventArgs e)
        {
            txtUsername.Clear();
            txtPassword.Clear();
            txtUsername.Focus();
        }

        private void btnSignUp_Click(object? sender, EventArgs e)
        {
            RegisterForm registerForm = new RegisterForm();
            registerForm.ShowDialog();
        }
    }
}
