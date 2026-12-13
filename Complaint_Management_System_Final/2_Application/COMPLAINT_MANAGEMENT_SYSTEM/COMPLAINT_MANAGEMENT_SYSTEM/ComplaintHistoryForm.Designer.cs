namespace COMPLAINT_MANAGEMENT_SYSTEM
{
    partial class ComplaintHistoryForm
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
            Label lblTitle;
            panel1 = new Panel();
            pnlHistoryInfo = new Panel();
            txtRemarks = new TextBox();
            cmbChangedBy = new ComboBox();
            cmbStatus = new ComboBox();
            txtChangedAt = new TextBox();
            txtHistoryID = new TextBox();
            lblRemarks = new Label();
            lblChangedBy = new Label();
            lblStatus = new Label();
            lblChangedAt = new Label();
            lblComplaint = new Label();
            lblHistoryID = new Label();
            btnView = new Button();
            btnSearch = new Button();
            dgvHistory = new DataGridView();
            colHistoryID = new DataGridViewTextBoxColumn();
            colComplaintID = new DataGridViewTextBoxColumn();
            colStatus = new DataGridViewTextBoxColumn();
            colChangedBy = new DataGridViewTextBoxColumn();
            colChangedAt = new DataGridViewTextBoxColumn();
            colRemarks = new DataGridViewTextBoxColumn();
            txtComplaintID = new TextBox();
            lblTitle = new Label();
            panel1.SuspendLayout();
            pnlHistoryInfo.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvHistory).BeginInit();
            SuspendLayout();
            // 
            // lblTitle
            // 
            lblTitle.Font = new Font("Segoe UI", 22F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblTitle.ForeColor = Color.DarkBlue;
            lblTitle.Location = new Point(0, 0);
            lblTitle.Name = "lblTitle";
            lblTitle.Size = new Size(984, 80);
            lblTitle.TabIndex = 0;
            lblTitle.Text = "\tComplaint History";
            lblTitle.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // panel1
            // 
            panel1.BackColor = Color.LightBlue;
            panel1.Controls.Add(lblTitle);
            panel1.Location = new Point(0, 0);
            panel1.Name = "panel1";
            panel1.Size = new Size(984, 80);
            panel1.TabIndex = 0;
            // 
            // pnlHistoryInfo
            // 
            pnlHistoryInfo.BorderStyle = BorderStyle.FixedSingle;
            pnlHistoryInfo.Controls.Add(txtComplaintID);
            pnlHistoryInfo.Controls.Add(txtRemarks);
            pnlHistoryInfo.Controls.Add(cmbChangedBy);
            pnlHistoryInfo.Controls.Add(cmbStatus);
            pnlHistoryInfo.Controls.Add(txtChangedAt);
            pnlHistoryInfo.Controls.Add(txtHistoryID);
            pnlHistoryInfo.Controls.Add(lblRemarks);
            pnlHistoryInfo.Controls.Add(lblChangedBy);
            pnlHistoryInfo.Controls.Add(lblStatus);
            pnlHistoryInfo.Controls.Add(lblChangedAt);
            pnlHistoryInfo.Controls.Add(lblComplaint);
            pnlHistoryInfo.Controls.Add(lblHistoryID);
            pnlHistoryInfo.Font = new Font("Segoe UI", 11F, FontStyle.Regular, GraphicsUnit.Point, 0);
            pnlHistoryInfo.Location = new Point(30, 110);
            pnlHistoryInfo.Name = "pnlHistoryInfo";
            pnlHistoryInfo.Size = new Size(920, 300);
            pnlHistoryInfo.TabIndex = 1;
            // 
            // txtRemarks
            // 
            txtRemarks.Location = new Point(600, 170);
            txtRemarks.Multiline = true;
            txtRemarks.Name = "txtRemarks";
            txtRemarks.ScrollBars = ScrollBars.Vertical;
            txtRemarks.Size = new Size(260, 100);
            txtRemarks.TabIndex = 11;
            // 
            // cmbChangedBy
            // 
            cmbChangedBy.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbChangedBy.FormattingEnabled = true;
            cmbChangedBy.Location = new Point(600, 100);
            cmbChangedBy.Name = "cmbChangedBy";
            cmbChangedBy.Size = new Size(260, 38);
            cmbChangedBy.TabIndex = 10;
            // 
            // cmbStatus
            // 
            cmbStatus.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbStatus.Font = new Font("Segoe UI", 11F, FontStyle.Regular, GraphicsUnit.Point, 0);
            cmbStatus.FormattingEnabled = true;
            cmbStatus.Location = new Point(600, 30);
            cmbStatus.Name = "cmbStatus";
            cmbStatus.Size = new Size(260, 38);
            cmbStatus.TabIndex = 9;
            // 
            // txtChangedAt
            // 
            txtChangedAt.Font = new Font("Segoe UI", 11F);
            txtChangedAt.Location = new Point(175, 170);
            txtChangedAt.Name = "txtChangedAt";
            txtChangedAt.Size = new Size(260, 37);
            txtChangedAt.TabIndex = 7;
            // 
            // txtHistoryID
            // 
            txtHistoryID.Font = new Font("Segoe UI", 11F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtHistoryID.Location = new Point(175, 30);
            txtHistoryID.Name = "txtHistoryID";
            txtHistoryID.Size = new Size(260, 37);
            txtHistoryID.TabIndex = 6;
            // 
            // lblRemarks
            // 
            lblRemarks.AutoSize = true;
            lblRemarks.Location = new Point(470, 175);
            lblRemarks.Name = "lblRemarks";
            lblRemarks.Size = new Size(100, 30);
            lblRemarks.TabIndex = 5;
            lblRemarks.Text = "\tRemarks:";
            // 
            // lblChangedBy
            // 
            lblChangedBy.AutoSize = true;
            lblChangedBy.Font = new Font("Segoe UI", 11F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblChangedBy.Location = new Point(470, 100);
            lblChangedBy.Name = "lblChangedBy";
            lblChangedBy.Size = new Size(135, 30);
            lblChangedBy.TabIndex = 4;
            lblChangedBy.Text = "\tChanged By:";
            // 
            // lblStatus
            // 
            lblStatus.AutoSize = true;
            lblStatus.Font = new Font("Segoe UI", 11F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblStatus.Location = new Point(470, 35);
            lblStatus.Name = "lblStatus";
            lblStatus.Size = new Size(75, 30);
            lblStatus.TabIndex = 3;
            lblStatus.Text = "Status:";
            // 
            // lblChangedAt
            // 
            lblChangedAt.AutoSize = true;
            lblChangedAt.Font = new Font("Segoe UI", 11F);
            lblChangedAt.Location = new Point(25, 175);
            lblChangedAt.Name = "lblChangedAt";
            lblChangedAt.Size = new Size(132, 30);
            lblChangedAt.TabIndex = 2;
            lblChangedAt.Text = "Changed At:";
            // 
            // lblComplaint
            // 
            lblComplaint.AutoSize = true;
            lblComplaint.Font = new Font("Segoe UI", 11F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblComplaint.Location = new Point(25, 100);
            lblComplaint.Name = "lblComplaint";
            lblComplaint.Size = new Size(144, 30);
            lblComplaint.TabIndex = 1;
            lblComplaint.Text = "Complaint ID:";
            // 
            // lblHistoryID
            // 
            lblHistoryID.AutoSize = true;
            lblHistoryID.Font = new Font("Segoe UI", 11F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblHistoryID.Location = new Point(25, 35);
            lblHistoryID.Name = "lblHistoryID";
            lblHistoryID.Size = new Size(114, 30);
            lblHistoryID.TabIndex = 0;
            lblHistoryID.Text = "History ID:";
            // 
            // btnView
            // 
            btnView.BackColor = Color.LightBlue;
            btnView.Font = new Font("Segoe UI", 10F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnView.ForeColor = Color.DarkBlue;
            btnView.Location = new Point(250, 420);
            btnView.Name = "btnView";
            btnView.Size = new Size(160, 45);
            btnView.TabIndex = 2;
            btnView.Text = "View";
            btnView.UseVisualStyleBackColor = false;
            // 
            // btnSearch
            // 
            btnSearch.BackColor = Color.LightGray;
            btnSearch.Font = new Font("Segoe UI", 10F);
            btnSearch.ForeColor = Color.DarkBlue;
            btnSearch.Location = new Point(550, 421);
            btnSearch.Name = "btnSearch";
            btnSearch.Size = new Size(160, 45);
            btnSearch.TabIndex = 3;
            btnSearch.Text = "Search";
            btnSearch.UseVisualStyleBackColor = false;
            // 
            // dgvHistory
            // 
            dgvHistory.AllowUserToAddRows = false;
            dgvHistory.AllowUserToDeleteRows = false;
            dgvHistory.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvHistory.BackgroundColor = Color.White;
            dgvHistory.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvHistory.Columns.AddRange(new DataGridViewColumn[] { colHistoryID, colComplaintID, colStatus, colChangedBy, colChangedAt, colRemarks });
            dgvHistory.Location = new Point(30, 470);
            dgvHistory.MultiSelect = false;
            dgvHistory.Name = "dgvHistory";
            dgvHistory.ReadOnly = true;
            dgvHistory.RowHeadersVisible = false;
            dgvHistory.RowHeadersWidth = 62;
            dgvHistory.Size = new Size(920, 180);
            dgvHistory.TabIndex = 4;
            // 
            // colHistoryID
            // 
            colHistoryID.HeaderText = "History ID";
            colHistoryID.MinimumWidth = 8;
            colHistoryID.Name = "colHistoryID";
            colHistoryID.ReadOnly = true;
            // 
            // colComplaintID
            // 
            colComplaintID.HeaderText = "Complaint ID";
            colComplaintID.MinimumWidth = 8;
            colComplaintID.Name = "colComplaintID";
            colComplaintID.ReadOnly = true;
            // 
            // colStatus
            // 
            colStatus.HeaderText = "Status";
            colStatus.MinimumWidth = 8;
            colStatus.Name = "colStatus";
            colStatus.ReadOnly = true;
            // 
            // colChangedBy
            // 
            colChangedBy.HeaderText = "Changed By";
            colChangedBy.MinimumWidth = 8;
            colChangedBy.Name = "colChangedBy";
            colChangedBy.ReadOnly = true;
            // 
            // colChangedAt
            // 
            colChangedAt.HeaderText = "Changed At";
            colChangedAt.MinimumWidth = 8;
            colChangedAt.Name = "colChangedAt";
            colChangedAt.ReadOnly = true;
            // 
            // colRemarks
            // 
            colRemarks.HeaderText = "Remarks";
            colRemarks.MinimumWidth = 8;
            colRemarks.Name = "colRemarks";
            colRemarks.ReadOnly = true;
            // 
            // txtComplaintID
            // 
            txtComplaintID.Location = new Point(175, 95);
            txtComplaintID.Name = "txtComplaintID";
            txtComplaintID.Size = new Size(260, 37);
            txtComplaintID.TabIndex = 12;
            // 
            // ComplaintHistoryForm
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(978, 644);
            Controls.Add(dgvHistory);
            Controls.Add(btnSearch);
            Controls.Add(btnView);
            Controls.Add(pnlHistoryInfo);
            Controls.Add(panel1);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            Name = "ComplaintHistoryForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "\tComplaint History";
            panel1.ResumeLayout(false);
            pnlHistoryInfo.ResumeLayout(false);
            pnlHistoryInfo.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgvHistory).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private Panel panel1;
        private Label lblTitle;
        private Panel pnlHistoryInfo;
        private TextBox txtRemarks;
        private ComboBox cmbChangedBy;
        private ComboBox cmbStatus;
        private TextBox txtChangedAt;
        private TextBox txtHistoryID;
        private Label lblRemarks;
        private Label lblChangedBy;
        private Label lblStatus;
        private Label lblChangedAt;
        private Label lblComplaint;
        private Label lblHistoryID;
        private Button btnView;
        private Button btnSearch;
        private DataGridView dgvHistory;
        private DataGridViewTextBoxColumn colHistoryID;
        private DataGridViewTextBoxColumn colComplaintID;
        private DataGridViewTextBoxColumn colStatus;
        private DataGridViewTextBoxColumn colChangedBy;
        private DataGridViewTextBoxColumn colChangedAt;
        private DataGridViewTextBoxColumn colRemarks;
        private TextBox txtComplaintID;
    }
}