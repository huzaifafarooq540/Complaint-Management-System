
using Complaint_Management_System;
using Microsoft.Data.SqlClient;
using System;
using System.Data;
using System.Windows.Forms;

namespace COMPLAINT_MANAGEMENT_SYSTEM
{
    public partial class RegisterForm : Form
    {
        private Panel pnlHeader;
        private Panel pnlRegister;

        private Label lblTitle;
        private Label lblUsername;
        private Label lblPassword;
        private Label lblFullName;
        private Label lblEmail;
        private Label lblContactNo;

        private TextBox txtUsername;
        private TextBox txtPassword;
        private TextBox txtFullName;
        private TextBox txtEmail;
        private TextBox txtContactNo;

        private Button btnRegister;
        private Button btnClear;
        private Button btnBack;

        public RegisterForm()
        {
            InitializeComponent();
            DesignRegisterForm();

            btnRegister.Click += btnRegister_Click;
            btnClear.Click += btnClear_Click;
            btnBack.Click += btnBack_Click;
        }

        private void DesignRegisterForm()
        {
            this.Text = "Customer Registration";
            this.Size = new System.Drawing.Size(1000, 700);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.BackColor = System.Drawing.Color.White;
            this.FormBorderStyle = FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.Font = new System.Drawing.Font("Segoe UI", 10);

            pnlHeader = new Panel();
            pnlHeader.Location = new System.Drawing.Point(0, 0);
            pnlHeader.Size = new System.Drawing.Size(984, 80);
            pnlHeader.BackColor = System.Drawing.Color.LightBlue;

            lblTitle = new Label();
            lblTitle.Text = "CREATE CUSTOMER ACCOUNT";
            lblTitle.Location = new System.Drawing.Point(0, 0);
            lblTitle.Size = new System.Drawing.Size(984, 80);
            lblTitle.Font = new System.Drawing.Font("Segoe UI", 20, System.Drawing.FontStyle.Bold);
            lblTitle.ForeColor = System.Drawing.Color.DarkBlue;
            lblTitle.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            lblTitle.AutoSize = false;

            pnlHeader.Controls.Add(lblTitle);
            this.Controls.Add(pnlHeader);

            pnlRegister = new Panel();
            pnlRegister.Location = new System.Drawing.Point(242, 115);
            pnlRegister.Size = new System.Drawing.Size(500, 455);
            pnlRegister.BackColor = System.Drawing.Color.White;
            pnlRegister.BorderStyle = BorderStyle.FixedSingle;

            lblUsername = CreateLabel("Username", 35, 35);
            txtUsername = CreateTextBox(180, 32);

            lblPassword = CreateLabel("Password", 35, 95);
            txtPassword = CreateTextBox(180, 92);
            txtPassword.UseSystemPasswordChar = true;

            lblFullName = CreateLabel("Full Name", 35, 155);
            txtFullName = CreateTextBox(180, 152);

            lblEmail = CreateLabel("Email", 35, 215);
            txtEmail = CreateTextBox(180, 212);

            lblContactNo = CreateLabel("Contact No", 35, 275);
            txtContactNo = CreateTextBox(180, 272);

            btnRegister = CreateButton("Register", 35, 345, System.Drawing.Color.LightBlue);
            btnClear = CreateButton("Clear", 180, 345, System.Drawing.Color.LightGray);
            btnBack = CreateButton("Back to Login", 325, 345, System.Drawing.Color.LightGray);

            pnlRegister.Controls.AddRange(new Control[]
            {
                lblUsername, txtUsername,
                lblPassword, txtPassword,
                lblFullName, txtFullName,
                lblEmail, txtEmail,
                lblContactNo, txtContactNo,
                btnRegister, btnClear, btnBack
            });

            this.Controls.Add(pnlRegister);

            // Limit typing to the size of the database columns.
            txtUsername.MaxLength = 50;
            txtPassword.MaxLength = 100;
            txtFullName.MaxLength = 100;
            txtEmail.MaxLength = 100;
            txtContactNo.MaxLength = 20;

            // Pressing Enter registers, Esc goes back to login.
            this.AcceptButton = btnRegister;
            this.CancelButton = btnBack;
        }

        private Label CreateLabel(string text, int x, int y)
        {
            return new Label
            {
                Text = text,
                Location = new System.Drawing.Point(x, y),
                Size = new System.Drawing.Size(130, 25),
                Font = new System.Drawing.Font("Segoe UI", 10, System.Drawing.FontStyle.Bold),
                ForeColor = System.Drawing.Color.DarkBlue,
                TextAlign = System.Drawing.ContentAlignment.MiddleLeft
            };
        }

        private TextBox CreateTextBox(int x, int y)
        {
            return new TextBox
            {
                Location = new System.Drawing.Point(x, y),
                Size = new System.Drawing.Size(275, 30),
                Font = new System.Drawing.Font("Segoe UI", 10)
            };
        }

        private Button CreateButton(string text, int x, int y, System.Drawing.Color color)
        {
            return new Button
            {
                Text = text,
                Location = new System.Drawing.Point(x, y),
                Size = new System.Drawing.Size(135, 45),
                BackColor = color,
                ForeColor = System.Drawing.Color.DarkBlue,
                Font = new System.Drawing.Font("Segoe UI", 10, System.Drawing.FontStyle.Bold),
                FlatStyle = FlatStyle.Flat,
                Cursor = Cursors.Hand
            };
        }

        private void btnRegister_Click(object? sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtUsername.Text) ||
                string.IsNullOrWhiteSpace(txtPassword.Text) ||
                string.IsNullOrWhiteSpace(txtFullName.Text))
            {
                MessageBox.Show("Username, password and full name are required.");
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
                {
                    string procedureMessage = "";

                    con.InfoMessage += (s, args) =>
                    {
                        procedureMessage = args.Message;
                    };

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
                            ? DBNull.Value
                            : txtEmail.Text.Trim();

                        cmd.Parameters.Add("@contact_no", SqlDbType.VarChar, 20).Value =
                            string.IsNullOrWhiteSpace(txtContactNo.Text)
                            ? DBNull.Value
                            : txtContactNo.Text.Trim();

                        cmd.Parameters.Add("@role", SqlDbType.VarChar, 20).Value = "Customer";

                        con.Open();

                        bool registered = false;

                        using (SqlDataReader reader = cmd.ExecuteReader())
                        {
                            if (reader.Read() && reader["new_id"] != DBNull.Value)
                            {
                                registered = true;
                            }
                        }

                        if (registered)
                        {
                            MessageBox.Show(
                                "Customer account created successfully. You can now login.",
                                "Registration Successful",
                                MessageBoxButtons.OK,
                                MessageBoxIcon.Information);

                            ClearFields();
                            this.Close();
                        }
                        else
                        {
                            MessageBox.Show(
                                string.IsNullOrWhiteSpace(procedureMessage)
                                ? "Registration could not be completed."
                                : procedureMessage,
                                "Registration Failed",
                                MessageBoxButtons.OK,
                                MessageBoxIcon.Warning);
                        }
                    }
                }
            }
            catch (SqlException ex) when (ex.Class == 16)
            {
                // Validation message raised by usp_AddUser (e.g. "Username already exists.")
                MessageBox.Show(ex.Message, "Registration Failed",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Database Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnClear_Click(object? sender, EventArgs e)
        {
            ClearFields();
        }

        private void btnBack_Click(object? sender, EventArgs e)
        {
            this.Close();
        }

        private void ClearFields()
        {
            txtUsername.Clear();
            txtPassword.Clear();
            txtFullName.Clear();
            txtEmail.Clear();
            txtContactNo.Clear();

            txtUsername.Focus();
        }
    }
}
