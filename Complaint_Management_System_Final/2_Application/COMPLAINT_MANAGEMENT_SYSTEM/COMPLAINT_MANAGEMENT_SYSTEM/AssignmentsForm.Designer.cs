namespace COMPLAINT_MANAGEMENT_SYSTEM
{
    partial class AssignmentsForm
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
            pnlAssignmentInfo = new Panel();
            cmbActive = new ComboBox();
            cmbPriority = new ComboBox();
            cmbStaff = new ComboBox();
            cmbComplaint = new ComboBox();
            txtRemarks = new TextBox();
            txtAssignmentID = new TextBox();
            lblActive = new Label();
            lblRemarks = new Label();
            lblPriority = new Label();
            lblStaff = new Label();
            label2 = new Label();
            lblAssignmentID = new Label();
            btnInsert = new Button();
            btnView = new Button();
            btnUpdate = new Button();
            btnDelete = new Button();
            btnClear = new Button();
            btnSearch = new Button();
            dgvAssignments = new DataGridView();
            colAssignmentID = new DataGridViewTextBoxColumn();
            colComplaint = new DataGridViewTextBoxColumn();
            colStaff = new DataGridViewTextBoxColumn();
            colPriority = new DataGridViewTextBoxColumn();
            colAssignedAt = new DataGridViewTextBoxColumn();
            colRemarks = new DataGridViewTextBoxColumn();
            colActive = new DataGridViewTextBoxColumn();
            pnlHeader.SuspendLayout();
            pnlAssignmentInfo.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvAssignments).BeginInit();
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
            lblTitle.Font = new Font("Segoe UI", 22F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblTitle.ForeColor = Color.DarkBlue;
            lblTitle.Location = new Point(0, 0);
            lblTitle.Name = "lblTitle";
            lblTitle.Size = new Size(984, 80);
            lblTitle.TabIndex = 0;
            lblTitle.Text = "Assignment Management";
            lblTitle.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // pnlAssignmentInfo
            // 
            pnlAssignmentInfo.BorderStyle = BorderStyle.FixedSingle;
            pnlAssignmentInfo.Controls.Add(cmbActive);
            pnlAssignmentInfo.Controls.Add(cmbPriority);
            pnlAssignmentInfo.Controls.Add(cmbStaff);
            pnlAssignmentInfo.Controls.Add(cmbComplaint);
            pnlAssignmentInfo.Controls.Add(txtRemarks);
            pnlAssignmentInfo.Controls.Add(txtAssignmentID);
            pnlAssignmentInfo.Controls.Add(lblActive);
            pnlAssignmentInfo.Controls.Add(lblRemarks);
            pnlAssignmentInfo.Controls.Add(lblPriority);
            pnlAssignmentInfo.Controls.Add(lblStaff);
            pnlAssignmentInfo.Controls.Add(label2);
            pnlAssignmentInfo.Controls.Add(lblAssignmentID);
            pnlAssignmentInfo.Location = new Point(30, 110);
            pnlAssignmentInfo.Name = "pnlAssignmentInfo";
            pnlAssignmentInfo.Size = new Size(920, 300);
            pnlAssignmentInfo.TabIndex = 1;
            // 
            // cmbActive
            // 
            cmbActive.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbActive.Font = new Font("Segoe UI", 11F, FontStyle.Regular, GraphicsUnit.Point, 0);
            cmbActive.FormattingEnabled = true;
            cmbActive.Location = new Point(605, 220);
            cmbActive.Name = "cmbActive";
            cmbActive.Size = new Size(260, 38);
            cmbActive.TabIndex = 11;
            // 
            // cmbPriority
            // 
            cmbPriority.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbPriority.Font = new Font("Segoe UI", 11F, FontStyle.Regular, GraphicsUnit.Point, 0);
            cmbPriority.FormattingEnabled = true;
            cmbPriority.Location = new Point(600, 30);
            cmbPriority.Name = "cmbPriority";
            cmbPriority.Size = new Size(260, 38);
            cmbPriority.TabIndex = 10;
            // 
            // cmbStaff
            // 
            cmbStaff.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbStaff.Font = new Font("Segoe UI", 11F, FontStyle.Regular, GraphicsUnit.Point, 0);
            cmbStaff.FormattingEnabled = true;
            cmbStaff.Location = new Point(175, 160);
            cmbStaff.Name = "cmbStaff";
            cmbStaff.Size = new Size(260, 38);
            cmbStaff.TabIndex = 9;
            // 
            // cmbComplaint
            // 
            cmbComplaint.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbComplaint.Font = new Font("Segoe UI", 11F, FontStyle.Regular, GraphicsUnit.Point, 0);
            cmbComplaint.FormattingEnabled = true;
            cmbComplaint.Location = new Point(175, 95);
            cmbComplaint.Name = "cmbComplaint";
            cmbComplaint.Size = new Size(260, 38);
            cmbComplaint.TabIndex = 8;
            // 
            // txtRemarks
            // 
            txtRemarks.Font = new Font("Segoe UI", 11F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtRemarks.Location = new Point(600, 95);
            txtRemarks.Multiline = true;
            txtRemarks.Name = "txtRemarks";
            txtRemarks.ScrollBars = ScrollBars.Vertical;
            txtRemarks.Size = new Size(260, 100);
            txtRemarks.TabIndex = 7;
            // 
            // txtAssignmentID
            // 
            txtAssignmentID.Font = new Font("Segoe UI", 11F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtAssignmentID.Location = new Point(175, 30);
            txtAssignmentID.Name = "txtAssignmentID";
            txtAssignmentID.Size = new Size(260, 37);
            txtAssignmentID.TabIndex = 6;
            // 
            // lblActive
            // 
            lblActive.AutoSize = true;
            lblActive.Font = new Font("Segoe UI", 11F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblActive.Location = new Point(470, 225);
            lblActive.Name = "lblActive";
            lblActive.Size = new Size(140, 30);
            lblActive.TabIndex = 5;
            lblActive.Text = "Active Status:";
            // 
            // lblRemarks
            // 
            lblRemarks.AutoSize = true;
            lblRemarks.Font = new Font("Segoe UI", 11F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblRemarks.Location = new Point(470, 100);
            lblRemarks.Name = "lblRemarks";
            lblRemarks.Size = new Size(100, 30);
            lblRemarks.TabIndex = 4;
            lblRemarks.Text = "\tRemarks:";
            // 
            // lblPriority
            // 
            lblPriority.AutoSize = true;
            lblPriority.Font = new Font("Segoe UI", 11F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblPriority.Location = new Point(470, 35);
            lblPriority.Name = "lblPriority";
            lblPriority.Size = new Size(87, 30);
            lblPriority.TabIndex = 3;
            lblPriority.Text = "Priority:";
            // 
            // lblStaff
            // 
            lblStaff.AutoSize = true;
            lblStaff.Font = new Font("Segoe UI", 11F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblStaff.Location = new Point(25, 165);
            lblStaff.Name = "lblStaff";
            lblStaff.Size = new Size(61, 30);
            lblStaff.TabIndex = 2;
            lblStaff.Text = "Staff:";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI", 11F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label2.Location = new Point(25, 100);
            label2.Name = "label2";
            label2.Size = new Size(117, 30);
            label2.TabIndex = 1;
            label2.Text = "Complaint:";
            // 
            // lblAssignmentID
            // 
            lblAssignmentID.AutoSize = true;
            lblAssignmentID.Font = new Font("Segoe UI", 11F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblAssignmentID.Location = new Point(25, 35);
            lblAssignmentID.Name = "lblAssignmentID";
            lblAssignmentID.Size = new Size(157, 30);
            lblAssignmentID.TabIndex = 0;
            lblAssignmentID.Text = "\tAssignment ID:";
            // 
            // btnInsert
            // 
            btnInsert.BackColor = Color.LightBlue;
            btnInsert.Font = new Font("Segoe UI", 10F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnInsert.ForeColor = Color.DarkBlue;
            btnInsert.Location = new Point(30, 430);
            btnInsert.Name = "btnInsert";
            btnInsert.Size = new Size(140, 45);
            btnInsert.TabIndex = 2;
            btnInsert.Text = "Insert";
            btnInsert.UseVisualStyleBackColor = false;
            // 
            // btnView
            // 
            btnView.BackColor = Color.LightGray;
            btnView.Font = new Font("Segoe UI", 10F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnView.ForeColor = Color.DarkBlue;
            btnView.Location = new Point(185, 430);
            btnView.Name = "btnView";
            btnView.Size = new Size(140, 45);
            btnView.TabIndex = 3;
            btnView.Text = "View";
            btnView.UseVisualStyleBackColor = false;
            // 
            // btnUpdate
            // 
            btnUpdate.BackColor = Color.LightBlue;
            btnUpdate.Font = new Font("Segoe UI", 10F);
            btnUpdate.ForeColor = Color.DarkBlue;
            btnUpdate.Location = new Point(340, 430);
            btnUpdate.Name = "btnUpdate";
            btnUpdate.Size = new Size(140, 45);
            btnUpdate.TabIndex = 4;
            btnUpdate.Text = "Update";
            btnUpdate.UseVisualStyleBackColor = false;
            // 
            // btnDelete
            // 
            btnDelete.BackColor = Color.LightGray;
            btnDelete.Font = new Font("Segoe UI", 10F);
            btnDelete.ForeColor = Color.DarkBlue;
            btnDelete.Location = new Point(495, 430);
            btnDelete.Name = "btnDelete";
            btnDelete.Size = new Size(140, 45);
            btnDelete.TabIndex = 5;
            btnDelete.Text = "Delete";
            btnDelete.UseVisualStyleBackColor = false;
            // 
            // btnClear
            // 
            btnClear.BackColor = Color.LightGray;
            btnClear.Font = new Font("Segoe UI", 10F);
            btnClear.ForeColor = Color.DarkBlue;
            btnClear.Location = new Point(805, 430);
            btnClear.Name = "btnClear";
            btnClear.Size = new Size(140, 45);
            btnClear.TabIndex = 6;
            btnClear.Text = "Clear";
            btnClear.UseVisualStyleBackColor = false;
            // 
            // btnSearch
            // 
            btnSearch.BackColor = Color.LightBlue;
            btnSearch.Font = new Font("Segoe UI", 10F);
            btnSearch.ForeColor = Color.DarkBlue;
            btnSearch.Location = new Point(650, 430);
            btnSearch.Name = "btnSearch";
            btnSearch.Size = new Size(140, 45);
            btnSearch.TabIndex = 7;
            btnSearch.Text = "Search";
            btnSearch.UseVisualStyleBackColor = false;
            // 
            // dgvAssignments
            // 
            dgvAssignments.AllowUserToAddRows = false;
            dgvAssignments.AllowUserToDeleteRows = false;
            dgvAssignments.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvAssignments.BackgroundColor = Color.White;
            dgvAssignments.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvAssignments.Columns.AddRange(new DataGridViewColumn[] { colAssignmentID, colComplaint, colStaff, colPriority, colAssignedAt, colRemarks, colActive });
            dgvAssignments.Location = new Point(30, 510);
            dgvAssignments.MultiSelect = false;
            dgvAssignments.Name = "dgvAssignments";
            dgvAssignments.ReadOnly = true;
            dgvAssignments.RowHeadersVisible = false;
            dgvAssignments.RowHeadersWidth = 62;
            dgvAssignments.Size = new Size(920, 150);
            dgvAssignments.TabIndex = 8;
            // 
            // colAssignmentID
            // 
            colAssignmentID.HeaderText = "Assignment ID";
            colAssignmentID.MinimumWidth = 8;
            colAssignmentID.Name = "colAssignmentID";
            colAssignmentID.ReadOnly = true;
            // 
            // colComplaint
            // 
            colComplaint.HeaderText = "Complaint";
            colComplaint.MinimumWidth = 8;
            colComplaint.Name = "colComplaint";
            colComplaint.ReadOnly = true;
            // 
            // colStaff
            // 
            colStaff.HeaderText = "Staff";
            colStaff.MinimumWidth = 8;
            colStaff.Name = "colStaff";
            colStaff.ReadOnly = true;
            // 
            // colPriority
            // 
            colPriority.HeaderText = "Priority";
            colPriority.MinimumWidth = 8;
            colPriority.Name = "colPriority";
            colPriority.ReadOnly = true;
            // 
            // colAssignedAt
            // 
            colAssignedAt.HeaderText = "Assigned At";
            colAssignedAt.MinimumWidth = 8;
            colAssignedAt.Name = "colAssignedAt";
            colAssignedAt.ReadOnly = true;
            // 
            // colRemarks
            // 
            colRemarks.HeaderText = "Remarks";
            colRemarks.MinimumWidth = 8;
            colRemarks.Name = "colRemarks";
            colRemarks.ReadOnly = true;
            // 
            // colActive
            // 
            colActive.HeaderText = "Active";
            colActive.MinimumWidth = 8;
            colActive.Name = "colActive";
            colActive.ReadOnly = true;
            // 
            // AssignmentsForm
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(978, 644);
            Controls.Add(dgvAssignments);
            Controls.Add(btnSearch);
            Controls.Add(btnClear);
            Controls.Add(btnDelete);
            Controls.Add(btnUpdate);
            Controls.Add(btnView);
            Controls.Add(btnInsert);
            Controls.Add(pnlAssignmentInfo);
            Controls.Add(pnlHeader);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            Name = "AssignmentsForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Assignment Management";
            pnlHeader.ResumeLayout(false);
            pnlAssignmentInfo.ResumeLayout(false);
            pnlAssignmentInfo.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgvAssignments).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private Panel pnlHeader;
        private Label lblTitle;
        private Panel pnlAssignmentInfo;
        private Label lblActive;
        private Label lblRemarks;
        private Label lblPriority;
        private Label lblStaff;
        private Label label2;
        private Label lblAssignmentID;
        private ComboBox cmbActive;
        private ComboBox cmbPriority;
        private ComboBox cmbStaff;
        private ComboBox cmbComplaint;
        private TextBox txtRemarks;
        private TextBox txtAssignmentID;
        private Button btnInsert;
        private Button btnView;
        private Button btnUpdate;
        private Button btnDelete;
        private Button btnClear;
        private Button btnSearch;
        private DataGridView dgvAssignments;
        private DataGridViewTextBoxColumn colAssignmentID;
        private DataGridViewTextBoxColumn colComplaint;
        private DataGridViewTextBoxColumn colStaff;
        private DataGridViewTextBoxColumn colPriority;
        private DataGridViewTextBoxColumn colAssignedAt;
        private DataGridViewTextBoxColumn colRemarks;
        private DataGridViewTextBoxColumn colActive;
    }
}