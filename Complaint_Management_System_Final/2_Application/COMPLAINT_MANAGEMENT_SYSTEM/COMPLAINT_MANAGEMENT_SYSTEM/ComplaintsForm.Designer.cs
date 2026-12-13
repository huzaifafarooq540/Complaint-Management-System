namespace COMPLAINT_MANAGEMENT_SYSTEM
{
    partial class ComplaintsForm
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
            pnlHeader = new Panel();
            lblTitle = new Label();
            pnlComplaintInfo = new Panel();
            cmbActive = new ComboBox();
            lblActive = new Label();
            lblCategory = new Label();
            lblCustomer = new Label();
            lblStatus = new Label();
            cmbStatus = new ComboBox();
            cmbCustomer = new ComboBox();
            cmbCategory = new ComboBox();
            txtDescription = new TextBox();
            txtComplaintID = new TextBox();
            txtComplaintTitle = new TextBox();
            lblDescription = new Label();
            lblComplaintTitle = new Label();
            lblComplaintID = new Label();
            btnInsert = new Button();
            btnView = new Button();
            btnUpdate = new Button();
            btnDelete = new Button();
            btnSearch = new Button();
            btnClear = new Button();
            dgvComplaints = new DataGridView();
            colComplaintID = new DataGridViewTextBoxColumn();
            colCategory = new DataGridViewTextBoxColumn();
            colTitle = new DataGridViewTextBoxColumn();
            colDescription = new DataGridViewTextBoxColumn();
            colStatus = new DataGridViewTextBoxColumn();
            colCreatedAt = new DataGridViewTextBoxColumn();
            colActive = new DataGridViewTextBoxColumn();
            pnlHeader.SuspendLayout();
            pnlComplaintInfo.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvComplaints).BeginInit();
            SuspendLayout();
            // 
            // pnlHeader
            // 
            pnlHeader.BackColor = Color.LightBlue;
            pnlHeader.Controls.Add(lblTitle);
            pnlHeader.Location = new Point(0, 0);
            pnlHeader.Name = "pnlHeader";
            pnlHeader.Size = new Size(984, 80);
            pnlHeader.TabIndex = 0;
            // 
            // lblTitle
            // 
            lblTitle.Font = new Font("Segoe UI", 20F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblTitle.ForeColor = Color.DarkBlue;
            lblTitle.Location = new Point(0, 0);
            lblTitle.Name = "lblTitle";
            lblTitle.Size = new Size(984, 80);
            lblTitle.TabIndex = 0;
            lblTitle.Text = "Complaint Management";
            lblTitle.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // pnlComplaintInfo
            // 
            pnlComplaintInfo.BorderStyle = BorderStyle.FixedSingle;
            pnlComplaintInfo.Controls.Add(cmbActive);
            pnlComplaintInfo.Controls.Add(lblActive);
            pnlComplaintInfo.Controls.Add(lblCategory);
            pnlComplaintInfo.Controls.Add(lblCustomer);
            pnlComplaintInfo.Controls.Add(lblStatus);
            pnlComplaintInfo.Controls.Add(cmbStatus);
            pnlComplaintInfo.Controls.Add(cmbCustomer);
            pnlComplaintInfo.Controls.Add(cmbCategory);
            pnlComplaintInfo.Controls.Add(txtDescription);
            pnlComplaintInfo.Controls.Add(txtComplaintID);
            pnlComplaintInfo.Controls.Add(txtComplaintTitle);
            pnlComplaintInfo.Controls.Add(lblDescription);
            pnlComplaintInfo.Controls.Add(lblComplaintTitle);
            pnlComplaintInfo.Controls.Add(lblComplaintID);
            pnlComplaintInfo.Location = new Point(30, 110);
            pnlComplaintInfo.Name = "pnlComplaintInfo";
            pnlComplaintInfo.Size = new Size(920, 310);
            pnlComplaintInfo.TabIndex = 1;
            // 
            // cmbActive
            // 
            cmbActive.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbActive.Font = new Font("Segoe UI", 11F, FontStyle.Regular, GraphicsUnit.Point, 0);
            cmbActive.FormattingEnabled = true;
            cmbActive.Location = new Point(175, 225);
            cmbActive.Name = "cmbActive";
            cmbActive.Size = new Size(260, 38);
            cmbActive.TabIndex = 13;
            // 
            // lblActive
            // 
            lblActive.AutoSize = true;
            lblActive.Font = new Font("Segoe UI", 11F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblActive.Location = new Point(25, 230);
            lblActive.Name = "lblActive";
            lblActive.Size = new Size(140, 30);
            lblActive.TabIndex = 12;
            lblActive.Text = "Active Status:";
            // 
            // lblCategory
            // 
            lblCategory.AutoSize = true;
            lblCategory.Font = new Font("Segoe UI", 11F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblCategory.Location = new Point(25, 165);
            lblCategory.Name = "lblCategory";
            lblCategory.Size = new Size(107, 30);
            lblCategory.TabIndex = 11;
            lblCategory.Text = "Category:";
            // 
            // lblCustomer
            // 
            lblCustomer.AutoSize = true;
            lblCustomer.Font = new Font("Segoe UI", 11F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblCustomer.Location = new Point(25, 100);
            lblCustomer.Name = "lblCustomer";
            lblCustomer.Size = new Size(112, 30);
            lblCustomer.TabIndex = 10;
            lblCustomer.Text = "\tCustomer:";
            // 
            // lblStatus
            // 
            lblStatus.AutoSize = true;
            lblStatus.Font = new Font("Segoe UI", 11F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblStatus.Location = new Point(470, 100);
            lblStatus.Name = "lblStatus";
            lblStatus.Size = new Size(75, 30);
            lblStatus.TabIndex = 9;
            lblStatus.Text = "Status:";
            // 
            // cmbStatus
            // 
            cmbStatus.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbStatus.Font = new Font("Segoe UI", 11F, FontStyle.Regular, GraphicsUnit.Point, 0);
            cmbStatus.FormattingEnabled = true;
            cmbStatus.Location = new Point(600, 95);
            cmbStatus.Name = "cmbStatus";
            cmbStatus.Size = new Size(260, 38);
            cmbStatus.TabIndex = 8;
            // 
            // cmbCustomer
            // 
            cmbCustomer.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbCustomer.Font = new Font("Segoe UI", 11F, FontStyle.Regular, GraphicsUnit.Point, 0);
            cmbCustomer.FormattingEnabled = true;
            cmbCustomer.Location = new Point(175, 95);
            cmbCustomer.Name = "cmbCustomer";
            cmbCustomer.Size = new Size(260, 38);
            cmbCustomer.TabIndex = 7;
            // 
            // cmbCategory
            // 
            cmbCategory.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbCategory.Font = new Font("Segoe UI", 11F, FontStyle.Regular, GraphicsUnit.Point, 0);
            cmbCategory.FormattingEnabled = true;
            cmbCategory.Location = new Point(175, 160);
            cmbCategory.Name = "cmbCategory";
            cmbCategory.Size = new Size(260, 38);
            cmbCategory.TabIndex = 6;
            // 
            // txtDescription
            // 
            txtDescription.Font = new Font("Segoe UI", 11F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtDescription.Location = new Point(600, 160);
            txtDescription.Multiline = true;
            txtDescription.Name = "txtDescription";
            txtDescription.ScrollBars = ScrollBars.Vertical;
            txtDescription.Size = new Size(250, 120);
            txtDescription.TabIndex = 5;
            // 
            // txtComplaintID
            // 
            txtComplaintID.Font = new Font("Segoe UI", 11F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtComplaintID.Location = new Point(175, 30);
            txtComplaintID.Name = "txtComplaintID";
            txtComplaintID.Size = new Size(260, 37);
            txtComplaintID.TabIndex = 4;
            // 
            // txtComplaintTitle
            // 
            txtComplaintTitle.Font = new Font("Segoe UI", 11F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtComplaintTitle.Location = new Point(600, 30);
            txtComplaintTitle.Name = "txtComplaintTitle";
            txtComplaintTitle.Size = new Size(260, 37);
            txtComplaintTitle.TabIndex = 3;
            // 
            // lblDescription
            // 
            lblDescription.AutoSize = true;
            lblDescription.Font = new Font("Segoe UI", 11F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblDescription.Location = new Point(470, 165);
            lblDescription.Name = "lblDescription";
            lblDescription.Size = new Size(127, 30);
            lblDescription.TabIndex = 2;
            lblDescription.Text = "Description:";
            // 
            // lblComplaintTitle
            // 
            lblComplaintTitle.AutoSize = true;
            lblComplaintTitle.Font = new Font("Segoe UI", 11F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblComplaintTitle.Location = new Point(470, 35);
            lblComplaintTitle.Name = "lblComplaintTitle";
            lblComplaintTitle.Size = new Size(59, 30);
            lblComplaintTitle.TabIndex = 1;
            lblComplaintTitle.Text = "\tTitle:";
            // 
            // lblComplaintID
            // 
            lblComplaintID.AutoSize = true;
            lblComplaintID.Font = new Font("Segoe UI", 11F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblComplaintID.Location = new Point(25, 35);
            lblComplaintID.Name = "lblComplaintID";
            lblComplaintID.Size = new Size(144, 30);
            lblComplaintID.TabIndex = 0;
            lblComplaintID.Text = "\tComplaint ID:";
            // 
            // btnInsert
            // 
            btnInsert.BackColor = Color.LightBlue;
            btnInsert.Font = new Font("Segoe UI", 10F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnInsert.ForeColor = Color.DarkBlue;
            btnInsert.Location = new Point(30, 440);
            btnInsert.Name = "btnInsert";
            btnInsert.Size = new Size(140, 45);
            btnInsert.TabIndex = 2;
            btnInsert.Text = "Insert";
            btnInsert.UseVisualStyleBackColor = false;
            // 
            // btnView
            // 
            btnView.BackColor = Color.LightGray;
            btnView.Font = new Font("Segoe UI", 10F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnView.ForeColor = Color.DarkBlue;
            btnView.Location = new Point(185, 440);
            btnView.Name = "btnView";
            btnView.Size = new Size(140, 45);
            btnView.TabIndex = 3;
            btnView.Text = "View";
            btnView.UseVisualStyleBackColor = false;
            // 
            // btnUpdate
            // 
            btnUpdate.BackColor = Color.LightBlue;
            btnUpdate.Font = new Font("Segoe UI", 10F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnUpdate.ForeColor = Color.DarkBlue;
            btnUpdate.Location = new Point(340, 440);
            btnUpdate.Name = "btnUpdate";
            btnUpdate.Size = new Size(140, 45);
            btnUpdate.TabIndex = 4;
            btnUpdate.Text = "Update";
            btnUpdate.UseVisualStyleBackColor = false;
            // 
            // btnDelete
            // 
            btnDelete.BackColor = Color.LightGray;
            btnDelete.Font = new Font("Segoe UI", 10F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnDelete.ForeColor = Color.DarkBlue;
            btnDelete.Location = new Point(495, 440);
            btnDelete.Name = "btnDelete";
            btnDelete.Size = new Size(140, 45);
            btnDelete.TabIndex = 5;
            btnDelete.Text = "Delete";
            btnDelete.UseVisualStyleBackColor = false;
            // 
            // btnSearch
            // 
            btnSearch.BackColor = Color.LightBlue;
            btnSearch.Font = new Font("Segoe UI", 10F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnSearch.ForeColor = Color.DarkBlue;
            btnSearch.Location = new Point(650, 440);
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
            btnClear.Location = new Point(805, 440);
            btnClear.Name = "btnClear";
            btnClear.Size = new Size(140, 45);
            btnClear.TabIndex = 7;
            btnClear.Text = "Clear";
            btnClear.UseVisualStyleBackColor = false;
            // 
            // dgvComplaints
            // 
            dgvComplaints.AllowUserToAddRows = false;
            dgvComplaints.AllowUserToDeleteRows = false;
            dgvComplaints.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvComplaints.BackgroundColor = Color.White;
            dgvComplaints.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvComplaints.Columns.AddRange(new DataGridViewColumn[] { colComplaintID, colCategory, colTitle, colDescription, colStatus, colCreatedAt, colActive });
            dgvComplaints.Location = new Point(30, 510);
            dgvComplaints.MultiSelect = false;
            dgvComplaints.Name = "dgvComplaints";
            dgvComplaints.ReadOnly = true;
            dgvComplaints.RowHeadersVisible = false;
            dgvComplaints.RowHeadersWidth = 62;
            dgvComplaints.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvComplaints.Size = new Size(920, 150);
            dgvComplaints.TabIndex = 8;
            // 
            // colComplaintID
            // 
            colComplaintID.HeaderText = "Complaint ID";
            colComplaintID.MinimumWidth = 8;
            colComplaintID.Name = "colComplaintID";
            colComplaintID.ReadOnly = true;
            // 
            // colCategory
            // 
            colCategory.HeaderText = "Category";
            colCategory.MinimumWidth = 8;
            colCategory.Name = "colCategory";
            colCategory.ReadOnly = true;
            // 
            // colTitle
            // 
            colTitle.HeaderText = "Title";
            colTitle.MinimumWidth = 8;
            colTitle.Name = "colTitle";
            colTitle.ReadOnly = true;
            // 
            // colDescription
            // 
            colDescription.HeaderText = "Description";
            colDescription.MinimumWidth = 8;
            colDescription.Name = "colDescription";
            colDescription.ReadOnly = true;
            // 
            // colStatus
            // 
            colStatus.HeaderText = "Status";
            colStatus.MinimumWidth = 8;
            colStatus.Name = "colStatus";
            colStatus.ReadOnly = true;
            // 
            // colCreatedAt
            // 
            colCreatedAt.HeaderText = "Created At";
            colCreatedAt.MinimumWidth = 8;
            colCreatedAt.Name = "colCreatedAt";
            colCreatedAt.ReadOnly = true;
            // 
            // colActive
            // 
            colActive.HeaderText = "Active";
            colActive.MinimumWidth = 8;
            colActive.Name = "colActive";
            colActive.ReadOnly = true;
            // 
            // ComplaintsForm
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(978, 644);
            Controls.Add(dgvComplaints);
            Controls.Add(btnClear);
            Controls.Add(btnSearch);
            Controls.Add(btnDelete);
            Controls.Add(btnUpdate);
            Controls.Add(btnView);
            Controls.Add(btnInsert);
            Controls.Add(pnlComplaintInfo);
            Controls.Add(pnlHeader);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            Name = "ComplaintsForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Complaints Management";
            pnlHeader.ResumeLayout(false);
            pnlComplaintInfo.ResumeLayout(false);
            pnlComplaintInfo.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgvComplaints).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private Panel pnlHeader;
        private Label lblTitle;
        private Panel pnlComplaintInfo;
        private TextBox txtDescription;
        private TextBox txtComplaintID;
        private TextBox txtComplaintTitle;
        private Label lblDescription;
        private Label lblComplaintTitle;
        private Label lblComplaintID;
        private Label lblCategory;
        private Label lblCustomer;
        private Label lblStatus;
        private ComboBox cmbStatus;
        private ComboBox cmbCustomer;
        private ComboBox cmbCategory;
        private ComboBox cmbActive;
        private Label lblActive;
        private Button btnInsert;
        private Button btnView;
        private Button btnUpdate;
        private Button btnDelete;
        private Button btnSearch;
        private Button btnClear;
        private DataGridView dgvComplaints;
        private DataGridViewTextBoxColumn colComplaintID;
        private DataGridViewTextBoxColumn colCategory;
        private DataGridViewTextBoxColumn colTitle;
        private DataGridViewTextBoxColumn colDescription;
        private DataGridViewTextBoxColumn colStatus;
        private DataGridViewTextBoxColumn colCreatedAt;
        private DataGridViewTextBoxColumn colActive;
    }
}