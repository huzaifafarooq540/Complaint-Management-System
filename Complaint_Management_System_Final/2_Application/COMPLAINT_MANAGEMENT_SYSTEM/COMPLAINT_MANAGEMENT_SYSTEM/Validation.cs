using System;
using System.Data;
using System.Linq;
using System.Text.RegularExpressions;
using System.Windows.Forms;
using Microsoft.Data.SqlClient;
using Complaint_Management_System;

namespace COMPLAINT_MANAGEMENT_SYSTEM
{
    // Input checks shared by all forms, so every screen gives the same kind of
    // message and puts the cursor on the field that needs fixing.
    public static class Validation
    {
        // Shows a warning and moves the cursor to the field with the problem.
        // Always returns false so it can be used as:  return Validation.Fail(...);
        public static bool Fail(Control field, string message)
        {
            MessageBox.Show(message, "Invalid Input",
                MessageBoxButtons.OK, MessageBoxIcon.Warning);

            field.Focus();
            return false;
        }

        // Field must not be empty (spaces only also counts as empty).
        public static bool Required(TextBox box, string fieldName)
        {
            if (string.IsNullOrWhiteSpace(box.Text))
                return Fail(box, fieldName + " is required.");

            return true;
        }

        // Field must not be longer than the database column.
        public static bool MaxLength(TextBox box, int max, string fieldName)
        {
            if (box.Text.Trim().Length > max)
                return Fail(box, fieldName + " cannot be longer than " + max + " characters.");

            return true;
        }

        // Optional email: empty is fine, otherwise it must look like name@domain.com
        public static bool OptionalEmail(TextBox box)
        {
            string email = box.Text.Trim();

            if (email == "")
                return true;

            if (!Regex.IsMatch(email, @"^[^@\s]+@[^@\s]+\.[^@\s]+$"))
                return Fail(box, "Enter a valid email address (for example name@gmail.com).");

            return true;
        }

        // Optional phone: empty is fine, otherwise digits with optional + - and spaces,
        // containing 7 to 15 digits (e.g. 03001234567 or +92 300 1234567).
        public static bool OptionalPhone(TextBox box)
        {
            string phone = box.Text.Trim();

            if (phone == "")
                return true;

            int digits = phone.Count(char.IsDigit);

            if (!Regex.IsMatch(phone, @"^\+?[0-9\- ]+$") || digits < 7 || digits > 15)
                return Fail(box, "Enter a valid contact number (digits only, for example 03001234567).");

            return true;
        }

        // True if another row already has this value (used for duplicate names).
        // table/idColumn/column are always fixed names written in our own code,
        // never user input, so building the query with them is safe.
        // SQL Server's default collation ignores upper/lower case, so
        // "internet" and "Internet" count as the same name.
        public static bool ValueExists(string table, string idColumn, string column,
                                       object value, int excludeId)
        {
            string query = "SELECT COUNT(*) FROM " + table +
                           " WHERE " + column + " = @value AND " + idColumn + " <> @id";

            using (SqlConnection con = DBConnection.GetConnection())
            using (SqlCommand cmd = new SqlCommand(query, con))
            {
                cmd.Parameters.AddWithValue("@value", value);
                cmd.Parameters.Add("@id", SqlDbType.Int).Value = excludeId;

                con.Open();
                return Convert.ToInt32(cmd.ExecuteScalar()) > 0;
            }
        }

        // Makes a grid read-only, one whole row selected at a time, and keeps it
        // inside the window (several grids were drawn past the bottom edge).
        public static void PrepareGrid(DataGridView grid)
        {
            grid.ReadOnly = true;
            grid.AllowUserToAddRows = false;
            grid.AllowUserToDeleteRows = false;
            grid.MultiSelect = false;
            grid.SelectionMode = DataGridViewSelectionMode.FullRowSelect;

            Control? parent = grid.Parent;

            if (parent != null)
            {
                int maxHeight = parent.ClientSize.Height - grid.Top - 10;

                if (maxHeight > 60 && grid.Height > maxHeight)
                    grid.Height = maxHeight;
            }
        }
    }
}
