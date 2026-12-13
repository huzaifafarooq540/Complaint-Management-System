namespace COMPLAINT_MANAGEMENT_SYSTEM
{
    partial class StaffForm
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            panel1 = new Panel();
            lblTitle = new Label();
            pnlStaffInfo = new Panel();
            cmbUser = new ComboBox();
            cmbActive = new ComboBox();
            txtPosition = new TextBox();
            txtDepartment = new TextBox();
            txtStaffID = new TextBox();
            lblDepartment = new Label();
            lblActive = new Label();
            lblUser = new Label();
            lblPosition = new Label();
            lblStaffID = new Label();
            btnInsert = new Button();
            btnView = new Button();
            btnUpdate = new Button();
            btnDelete = new Button();
            btnSearch = new Button();
            btnClear = new Button();
            dgvStaff = new DataGridView();
            colStaffID = new DataGridViewTextBoxColumn();
            colUser = new DataGridViewTextBoxColumn();
            colDepartment = new DataGridViewTextBoxColumn();
            colPosition = new DataGridViewTextBoxColumn();
            colActive = new DataGridViewTextBoxColumn();
            colCreatedAt = new DataGridViewTextBoxColumn();
            panel1.SuspendLayout();
            pnlStaffInfo.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvStaff).BeginInit();
            SuspendLayout();
            // 
            // panel1
            // 
            panel1.BackColor = Color.LightBlue;
            panel1.Controls.Add(lblTitle);
            panel1.Font = new Font("Segoe UI", 22F, FontStyle.Bold, GraphicsUnit.Point, 0);
            panel1.ForeColor = Color.DarkBlue;
            panel1.Location = new Point(0, 0);
            panel1.Name = "panel1";
            panel1.Size = new Size(984, 80);
            panel1.TabIndex = 0;
            // 
            // lblTitle
            // 
            lblTitle.Location = new Point(0, 0);
            lblTitle.Name = "lblTitle";
            lblTitle.Size = new Size(984, 80);
            lblTitle.TabIndex = 0;
            lblTitle.Text = "\tStaff Management";
            lblTitle.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // pnlStaffInfo
            // 
            pnlStaffInfo.BorderStyle = BorderStyle.FixedSingle;
            pnlStaffInfo.Controls.Add(cmbUser);
            pnlStaffInfo.Controls.Add(cmbActive);
            pnlStaffInfo.Controls.Add(txtPosition);
            pnlStaffInfo.Controls.Add(txtDepartment);
            pnlStaffInfo.Controls.Add(txtStaffID);
            pnlStaffInfo.Controls.Add(lblDepartment);
            pnlStaffInfo.Controls.Add(lblActive);
            pnlStaffInfo.Controls.Add(lblUser);
            pnlStaffInfo.Controls.Add(lblPosition);
            pnlStaffInfo.Controls.Add(lblStaffID);
            pnlStaffInfo.Location = new Point(30, 110);
            pnlStaffInfo.Name = "pnlStaffInfo";
            pnlStaffInfo.Size = new Size(920, 300);
            pnlStaffInfo.TabIndex = 1;
            // 
            // cmbUser
            // 
            cmbUser.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbUser.Font = new Font("Segoe UI", 11F, FontStyle.Regular, GraphicsUnit.Point, 0);
            cmbUser.FormattingEnabled = true;
            cmbUser.Location = new Point(175, 95);
            cmbUser.Name = "cmbUser";
            cmbUser.Size = new Size(260, 38);
            cmbUser.TabIndex = 9;
            // 
            // cmbActive
            // 
            cmbActive.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbActive.Font = new Font("Segoe UI", 11F, FontStyle.Regular, GraphicsUnit.Point, 0);
            cmbActive.FormattingEnabled = true;
            cmbActive.Location = new Point(610, 95);
            cmbActive.Name = "cmbActive";
            cmbActive.Size = new Size(260, 38);
            cmbActive.TabIndex = 8;
            // 
            // txtPosition
            // 
            txtPosition.Font = new Font("Segoe UI", 11F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtPosition.Location = new Point(600, 30);
            txtPosition.Name = "txtPosition";
            txtPosition.Size = new Size(260, 37);
            txtPosition.TabIndex = 7;
            // 
            // txtDepartment
            // 
            txtDepartment.Font = new Font("Segoe UI", 11F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtDepartment.Location = new Point(175, 160);
            txtDepartment.Name = "txtDepartment";
            txtDepartment.Size = new Size(260, 37);
            txtDepartment.TabIndex = 6;
            // 
            // txtStaffID
            // 
            txtStaffID.Font = new Font("Segoe UI", 11F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtStaffID.Location = new Point(175, 30);
            txtStaffID.Name = "txtStaffID";
            txtStaffID.Size = new Size(260, 37);
            txtStaffID.TabIndex = 5;
            // 
            // lblDepartment
            // 
            lblDepartment.AutoSize = true;
            lblDepartment.Font = new Font("Segoe UI", 11F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblDepartment.Location = new Point(25, 165);
            lblDepartment.Name = "lblDepartment";
            lblDepartment.Size = new Size(134, 30);
            lblDepartment.TabIndex = 4;
            lblDepartment.Text = "Department:";
            // 
            // lblActive
            // 
            lblActive.AutoSize = true;
            lblActive.Font = new Font("Segoe UI", 11F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblActive.Location = new Point(470, 100);
            lblActive.Name = "lblActive";
            lblActive.Size = new Size(140, 30);
            lblActive.TabIndex = 3;
            lblActive.Text = "\tActive Status:";
            // 
            // lblUser
            // 
            lblUser.AutoSize = true;
            lblUser.Font = new Font("Segoe UI", 11F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblUser.Location = new Point(25, 100);
            lblUser.Name = "lblUser";
            lblUser.Size = new Size(62, 30);
            lblUser.TabIndex = 2;
            lblUser.Text = "User:";
            // 
            // lblPosition
            // 
            lblPosition.AutoSize = true;
            lblPosition.Font = new Font("Segoe UI", 11F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblPosition.Location = new Point(470, 35);
            lblPosition.Name = "lblPosition";
            lblPosition.Size = new Size(93, 30);
            lblPosition.TabIndex = 1;
            lblPosition.Text = "Position:";
            // 
            // lblStaffID
            // 
            lblStaffID.AutoSize = true;
            lblStaffID.Location = new Point(25, 35);
            lblStaffID.Name = "lblStaffID";
            lblStaffID.Size = new Size(75, 25);
            lblStaffID.TabIndex = 0;
            lblStaffID.Text = "Staff ID:";
            // 
            // btnInsert
            // 
            btnInsert.BackColor = Color.LightBlue;
            btnInsert.Font = new Font("Segoe UI", 10F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnInsert.ForeColor = Color.DarkBlue;
            btnInsert.Location = new Point(30, 430);
            btnInsert.Name = "btnInsert";
            btnInsert.Size = new Size(140, 40);
            btnInsert.TabIndex = 2;
            btnInsert.Text = "Insert";
            btnInsert.UseVisualStyleBackColor = false;
            // 
            // btnView
            // 
            btnView.BackColor = Color.LightGray;
            btnView.Font = new Font("Segoe UI", 10F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnView.ForeColor = Color.DarkBlue;
            btnView.Location = new Point(185, 430);
            btnView.Name = "btnView";
            btnView.Size = new Size(140, 40);
            btnView.TabIndex = 3;
            btnView.Text = "View";
            btnView.UseVisualStyleBackColor = false;
            // 
            // btnUpdate
            // 
            btnUpdate.BackColor = Color.LightBlue;
            btnUpdate.Font = new Font("Segoe UI", 10F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnUpdate.ForeColor = Color.DarkBlue;
            btnUpdate.Location = new Point(340, 430);
            btnUpdate.Name = "btnUpdate";
            btnUpdate.Size = new Size(140, 40);
            btnUpdate.TabIndex = 4;
            btnUpdate.Text = "Update";
            btnUpdate.UseVisualStyleBackColor = false;
            // 
            // btnDelete
            // 
            btnDelete.BackColor = Color.LightGray;
            btnDelete.Font = new Font("Segoe UI", 10F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnDelete.ForeColor = Color.DarkBlue;
            btnDelete.Location = new Point(495, 430);
            btnDelete.Name = "btnDelete";
            btnDelete.Size = new Size(140, 40);
            btnDelete.TabIndex = 5;
            btnDelete.Text = "Delete";
            btnDelete.UseVisualStyleBackColor = false;
            // 
            // btnSearch
            // 
            btnSearch.BackColor = Color.LightBlue;
            btnSearch.Font = new Font("Segoe UI", 10F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnSearch.ForeColor = Color.DarkBlue;
            btnSearch.Location = new Point(650, 430);
            btnSearch.Name = "btnSearch";
            btnSearch.Size = new Size(140, 45);
            btnSearch.TabIndex = 6;
            btnSearch.Text = "Search";
            btnSearch.UseVisualStyleBackColor = false;
            // 
            // btnClear
            // 
            btnClear.BackColor = Color.LightGray;
            btnClear.Font = new Font("Segoe UI", 10F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnClear.ForeColor = Color.DarkBlue;
            btnClear.Location = new Point(805, 430);
            btnClear.Name = "btnClear";
            btnClear.Size = new Size(140, 40);
            btnClear.TabIndex = 7;
            btnClear.Text = "Clear";
            btnClear.UseVisualStyleBackColor = false;
            // 
            // dgvStaff
            // 
            dgvStaff.AllowUserToAddRows = false;
            dgvStaff.AllowUserToDeleteRows = false;
            dgvStaff.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvStaff.BackgroundColor = SystemColors.Control;
            dgvStaff.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvStaff.Columns.AddRange(new DataGridViewColumn[] { colStaffID, colUser, colDepartment, colPosition, colActive, colCreatedAt });
            dgvStaff.Location = new Point(30, 510);
            dgvStaff.MultiSelect = false;
            dgvStaff.Name = "dgvStaff";
            dgvStaff.ReadOnly = true;
            dgvStaff.RowHeadersVisible = false;
            dgvStaff.RowHeadersWidth = 62;
            dgvStaff.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvStaff.Size = new Size(920, 150);
            dgvStaff.TabIndex = 8;
            // 
            // colStaffID
            // 
            colStaffID.HeaderText = "Staff ID";
            colStaffID.MinimumWidth = 8;
            colStaffID.Name = "colStaffID";
            colStaffID.ReadOnly = true;
            // 
            // colUser
            // 
            colUser.HeaderText = "User";
            colUser.MinimumWidth = 8;
            colUser.Name = "colUser";
            colUser.ReadOnly = true;
            // 
            // colDepartment
            // 
            colDepartment.HeaderText = "Department";
            colDepartment.MinimumWidth = 8;
            colDepartment.Name = "colDepartment";
            colDepartment.ReadOnly = true;
            // 
            // colPosition
            // 
            colPosition.HeaderText = "Position";
            colPosition.MinimumWidth = 8;
            colPosition.Name = "colPosition";
            colPosition.ReadOnly = true;
            // 
            // colActive
            // 
            colActive.HeaderText = "Active";
            colActive.MinimumWidth = 8;
            colActive.Name = "colActive";
            colActive.ReadOnly = true;
            // 
            // colCreatedAt
            // 
            colCreatedAt.HeaderText = "Created At";
            colCreatedAt.MinimumWidth = 8;
            colCreatedAt.Name = "colCreatedAt";
            colCreatedAt.ReadOnly = true;
            // 
            // StaffForm
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(978, 644);
            Controls.Add(dgvStaff);
            Controls.Add(btnClear);
            Controls.Add(btnSearch);
            Controls.Add(btnDelete);
            Controls.Add(btnUpdate);
            Controls.Add(btnView);
            Controls.Add(btnInsert);
            Controls.Add(pnlStaffInfo);
            Controls.Add(panel1);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MinimizeBox = false;
            Name = "StaffForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Staff Management";
            panel1.ResumeLayout(false);
            pnlStaffInfo.ResumeLayout(false);
            pnlStaffInfo.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgvStaff).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private Panel panel1;
        private Label lblTitle;
        private Panel pnlStaffInfo;
        private ComboBox cmbUser;
        private ComboBox cmbActive;
        private TextBox txtPosition;
        private TextBox txtDepartment;
        private TextBox txtStaffID;
        private Label lblDepartment;
        private Label lblActive;
        private Label lblUser;
        private Label lblPosition;
        private Label lblStaffID;
        private Button btnInsert;
        private Button btnView;
        private Button btnUpdate;
        private Button btnDelete;
        private Button btnSearch;
        private Button btnClear;
        private DataGridView dgvStaff;
        private DataGridViewTextBoxColumn colStaffID;
        private DataGridViewTextBoxColumn colUser;
        private DataGridViewTextBoxColumn colDepartment;
        private DataGridViewTextBoxColumn colPosition;
        private DataGridViewTextBoxColumn colActive;
        private DataGridViewTextBoxColumn colCreatedAt;
    }
}