
using System;
using System.Data;
using System.Windows.Forms;
using Microsoft.Data.SqlClient;
using Complaint_Management_System;

namespace COMPLAINT_MANAGEMENT_SYSTEM
{
    public partial class CategoriesForm : Form
    {
        public CategoriesForm()
        {
            InitializeComponent();

            // Logout closes this window and returns to the Login form.
            LogoutHelper.AddLogoutButton(this);

            // Limit typing to the size of the database columns.
            txtCategoryID.MaxLength = 10;
            txtCategoryName.MaxLength = 100;
            txtDescription.MaxLength = 255;
            Validation.PrepareGrid(dgvCategories);

            cmbActive.Items.Clear();
            cmbActive.Items.Add("Active");
            cmbActive.Items.Add("Inactive");

            // Editable so an ID can be typed and searched.
            txtCategoryID.ReadOnly = false;

            btnInsert.Click += btnInsert_Click;
            btnView.Click += btnView_Click;
            btnUpdate.Click += btnUpdate_Click;
            btnDelete.Click += btnDelete_Click;
            btnSearch.Click += btnSearch_Click;
            btnClear.Click += btnClear_Click;
            dgvCategories.CellClick += dgvCategories_CellClick;

            LoadCategories();
        }

        private void LoadCategories()
        {
            try
            {
                using (SqlConnection con = DBConnection.GetConnection())
                {
                    string query = @"
                        SELECT category_id, category_name, description,
                        CASE WHEN is_active = 1 THEN 'Active'
                        ELSE 'Inactive' END AS active_status
                        FROM Categories
                        ORDER BY category_id";

                    using (SqlDataAdapter da = new SqlDataAdapter(query, con))
                    {
                        DataTable dt = new DataTable();
                        da.Fill(dt);
                        dgvCategories.Rows.Clear();

                        foreach (DataRow row in dt.Rows)
                        {
                            dgvCategories.Rows.Add(
                                row["category_id"],
                                row["category_name"],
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
            if (!Validation.Required(txtCategoryName, "Category name") ||
                !Validation.MaxLength(txtCategoryName, 100, "Category name") ||
                !Validation.MaxLength(txtDescription, 255, "Description"))
                return false;

            try
            {
                if (Validation.ValueExists("Categories", "category_id", "category_name",
                                           txtCategoryName.Text.Trim(), excludeId))
                    return Validation.Fail(txtCategoryName, "\"" + txtCategoryName.Text.Trim() + "\" already exists.");
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
                return false;
            }

            return true;
        }

        private void btnInsert_Click(object sender, EventArgs e)
        {
            if (txtCategoryName.Text.Trim() == "")
            {
                MessageBox.Show("Enter category name.");
                return;
            }

            if (!ValidateInputs(0))
                return;


            try
            {
                using (SqlConnection con = DBConnection.GetConnection())
                {
                    string query = @"
                        INSERT INTO Categories
                        (category_name, description, is_active)
                        VALUES (@name, @description, @active)";

                    using (SqlCommand cmd = new SqlCommand(query, con))
                    {
                        cmd.Parameters.Add("@name", SqlDbType.VarChar, 100).Value =
                            txtCategoryName.Text.Trim();

                        cmd.Parameters.Add("@description", SqlDbType.Text).Value =
                            string.IsNullOrWhiteSpace(txtDescription.Text)
                            ? DBNull.Value : txtDescription.Text.Trim();

                        cmd.Parameters.Add("@active", SqlDbType.Bit).Value =
                            cmbActive.Text != "Inactive";

                        con.Open();
                        cmd.ExecuteNonQuery();
                    }
                }

                MessageBox.Show("Category added successfully.");
                ClearFields();
                LoadCategories();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void btnView_Click(object sender, EventArgs e)
        {
            LoadCategories();
        }

        private void btnUpdate_Click(object sender, EventArgs e)
        {
            if (!int.TryParse(txtCategoryID.Text, out int categoryID))
            {
                MessageBox.Show("Select a category first.");
                return;
            }

            if (txtCategoryName.Text.Trim() == "")
            {
                MessageBox.Show("Enter category name.");
                return;
            }

            if (!ValidateInputs(categoryID))
                return;


            try
            {
                using (SqlConnection con = DBConnection.GetConnection())
                {
                    string query = @"
                        UPDATE Categories
                        SET category_name = @name,
                            description = @description,
                            is_active = @active
                        WHERE category_id = @id";

                    using (SqlCommand cmd = new SqlCommand(query, con))
                    {
                        cmd.Parameters.Add("@id", SqlDbType.Int).Value = categoryID;
                        cmd.Parameters.Add("@name", SqlDbType.VarChar, 100).Value =
                            txtCategoryName.Text.Trim();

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

                MessageBox.Show("Category updated successfully.");
                ClearFields();
                LoadCategories();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (!int.TryParse(txtCategoryID.Text, out int categoryID))
            {
                MessageBox.Show("Select a category first.");
                return;
            }

            DialogResult result = MessageBox.Show(
                "Are you sure you want to deactivate this category?",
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
                            UPDATE Categories
                            SET is_active = 0
                            WHERE category_id = @id";

                        using (SqlCommand cmd = new SqlCommand(query, con))
                        {
                            cmd.Parameters.Add("@id", SqlDbType.Int).Value = categoryID;
                            con.Open();
                            if (cmd.ExecuteNonQuery() == 0)
                            {
                                MessageBox.Show("Record not found. Check the ID.");
                                return;
                            }
                        }
                    }

                    MessageBox.Show("Category deactivated successfully.");
                    ClearFields();
                    LoadCategories();
                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.Message);
                }
            }
        }

        private void btnSearch_Click(object sender, EventArgs e)
        {
            if (!int.TryParse(txtCategoryID.Text, out int categoryID))
            {
                MessageBox.Show("Enter a valid Category ID.");
                return;
            }

            try
            {
                using (SqlConnection con = DBConnection.GetConnection())
                {
                    string query = @"
                        SELECT category_id, category_name, description, is_active
                        FROM Categories
                        WHERE category_id = @id";

                    using (SqlCommand cmd = new SqlCommand(query, con))
                    {
                        cmd.Parameters.Add("@id", SqlDbType.Int).Value = categoryID;
                        con.Open();

                        using (SqlDataReader reader = cmd.ExecuteReader())
                        {
                            if (reader.Read())
                            {
                                txtCategoryID.Text = reader["category_id"].ToString();
                                txtCategoryName.Text = reader["category_name"].ToString();

                                txtDescription.Text =
                                    reader["description"] == DBNull.Value
                                    ? "" : reader["description"].ToString();

                                cmbActive.Text =
                                    Convert.ToBoolean(reader["is_active"])
                                    ? "Active" : "Inactive";
                            }
                            else
                            {
                                MessageBox.Show("Category not found.");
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

        private void dgvCategories_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0)
                return;

            DataGridViewRow row = dgvCategories.Rows[e.RowIndex];

            txtCategoryID.Text = row.Cells[0].Value?.ToString();
            txtCategoryName.Text = row.Cells[1].Value?.ToString();
            txtDescription.Text = row.Cells[2].Value?.ToString();
            cmbActive.Text = row.Cells[3].Value?.ToString();
        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            ClearFields();
        }

        private void ClearFields()
        {
            txtCategoryID.Clear();
            txtCategoryName.Clear();
            txtDescription.Clear();
            cmbActive.SelectedIndex = -1;
        }
    }
}
