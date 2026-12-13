namespace COMPLAINT_MANAGEMENT_SYSTEM
{
    partial class DashboardForm
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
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
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            pnlHeader = new Panel();
            lblDashboardTitle = new Label();
            pnlTotal = new Panel();
            lblTotalCount = new Label();
            lblTotalTitle = new Label();
            pnlPending = new Panel();
            lblPendingCount = new Label();
            lblPendingTitle = new Label();
            pnlResolved = new Panel();
            lblResolvedCount = new Label();
            lblResolvedTitle = new Label();
            pnlStaff = new Panel();
            lblStaffCount = new Label();
            lblStaffTitle = new Label();
            lblQuickAccess = new Label();
            btnUsers = new Button();
            btnComplaints = new Button();
            btnStaff = new Button();
            btnCategories = new Button();
            btnStatuses = new Button();
            btnPriorities = new Button();
            btnAssignments = new Button();
            btnHistory = new Button();
            pnlHeader.SuspendLayout();
            pnlTotal.SuspendLayout();
            pnlPending.SuspendLayout();
            pnlResolved.SuspendLayout();
            pnlStaff.SuspendLayout();
            SuspendLayout();
            // 
            // pnlHeader
            // 
            pnlHeader.BackColor = Color.LightBlue;
            pnlHeader.Controls.Add(lblDashboardTitle);
            pnlHeader.Font = new Font("Segoe UI", 20F, FontStyle.Bold, GraphicsUnit.Point, 0);
            pnlHeader.Location = new Point(0, 0);
            pnlHeader.Name = "pnlHeader";
            pnlHeader.Size = new Size(984, 90);
            pnlHeader.TabIndex = 0;
            // 
            // lblDashboardTitle
            // 
            lblDashboardTitle.ForeColor = Color.DarkBlue;
            lblDashboardTitle.Location = new Point(0, 0);
            lblDashboardTitle.Name = "lblDashboardTitle";
            lblDashboardTitle.Size = new Size(984, 90);
            lblDashboardTitle.TabIndex = 0;
            lblDashboardTitle.Text = "\tComplaint Management System";
            lblDashboardTitle.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // pnlTotal
            // 
            pnlTotal.BackColor = Color.LightBlue;
            pnlTotal.BorderStyle = BorderStyle.FixedSingle;
            pnlTotal.Controls.Add(lblTotalCount);
            pnlTotal.Controls.Add(lblTotalTitle);
            pnlTotal.Location = new Point(25, 130);
            pnlTotal.Name = "pnlTotal";
            pnlTotal.Size = new Size(210, 120);
            pnlTotal.TabIndex = 1;
            // 
            // lblTotalCount
            // 
            lblTotalCount.Font = new Font("Segoe UI", 22F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblTotalCount.Location = new Point(5, 55);
            lblTotalCount.Name = "lblTotalCount";
            lblTotalCount.Size = new Size(200, 50);
            lblTotalCount.TabIndex = 1;
            lblTotalCount.Text = "\t0";
            lblTotalCount.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // lblTotalTitle
            // 
            lblTotalTitle.BackColor = Color.LightBlue;
            lblTotalTitle.Font = new Font("Segoe UI", 11F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblTotalTitle.ForeColor = Color.DarkBlue;
            lblTotalTitle.Location = new Point(5, 15);
            lblTotalTitle.Name = "lblTotalTitle";
            lblTotalTitle.Size = new Size(200, 35);
            lblTotalTitle.TabIndex = 0;
            lblTotalTitle.Text = "\tTotal Complaints";
            lblTotalTitle.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // pnlPending
            // 
            pnlPending.BackColor = Color.LightGray;
            pnlPending.BorderStyle = BorderStyle.FixedSingle;
            pnlPending.Controls.Add(lblPendingCount);
            pnlPending.Controls.Add(lblPendingTitle);
            pnlPending.Cursor = Cursors.No;
            pnlPending.Location = new Point(265, 130);
            pnlPending.Name = "pnlPending";
            pnlPending.Size = new Size(210, 120);
            pnlPending.TabIndex = 2;
            // 
            // lblPendingCount
            // 
            lblPendingCount.Font = new Font("Segoe UI", 22F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblPendingCount.Location = new Point(5, 55);
            lblPendingCount.Name = "lblPendingCount";
            lblPendingCount.Size = new Size(200, 50);
            lblPendingCount.TabIndex = 1;
            lblPendingCount.Text = "\t0";
            lblPendingCount.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // lblPendingTitle
            // 
            lblPendingTitle.Font = new Font("Segoe UI", 11F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblPendingTitle.ForeColor = Color.DarkBlue;
            lblPendingTitle.Location = new Point(5, 15);
            lblPendingTitle.Name = "lblPendingTitle";
            lblPendingTitle.Size = new Size(200, 35);
            lblPendingTitle.TabIndex = 0;
            lblPendingTitle.Text = "Pending Complaints";
            lblPendingTitle.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // pnlResolved
            // 
            pnlResolved.BackColor = Color.LightBlue;
            pnlResolved.BorderStyle = BorderStyle.FixedSingle;
            pnlResolved.Controls.Add(lblResolvedCount);
            pnlResolved.Controls.Add(lblResolvedTitle);
            pnlResolved.Location = new Point(505, 130);
            pnlResolved.Name = "pnlResolved";
            pnlResolved.Size = new Size(210, 120);
            pnlResolved.TabIndex = 3;
            // 
            // lblResolvedCount
            // 
            lblResolvedCount.Font = new Font("Segoe UI", 22F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblResolvedCount.Location = new Point(5, 55);
            lblResolvedCount.Name = "lblResolvedCount";
            lblResolvedCount.Size = new Size(200, 50);
            lblResolvedCount.TabIndex = 1;
            lblResolvedCount.Text = "\t0";
            lblResolvedCount.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // lblResolvedTitle
            // 
            lblResolvedTitle.Font = new Font("Segoe UI", 11F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblResolvedTitle.ForeColor = Color.DarkBlue;
            lblResolvedTitle.Location = new Point(5, 15);
            lblResolvedTitle.Name = "lblResolvedTitle";
            lblResolvedTitle.Size = new Size(200, 35);
            lblResolvedTitle.TabIndex = 0;
            lblResolvedTitle.Text = "\tResolved Complaints";
            lblResolvedTitle.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // pnlStaff
            // 
            pnlStaff.BorderStyle = BorderStyle.FixedSingle;
            pnlStaff.Controls.Add(lblStaffCount);
            pnlStaff.Controls.Add(lblStaffTitle);
            pnlStaff.Location = new Point(745, 130);
            pnlStaff.Name = "pnlStaff";
            pnlStaff.Size = new Size(210, 120);
            pnlStaff.TabIndex = 4;
            // 
            // lblStaffCount
            // 
            lblStaffCount.Font = new Font("Segoe UI", 22F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblStaffCount.Location = new Point(5, 55);
            lblStaffCount.Name = "lblStaffCount";
            lblStaffCount.Size = new Size(200, 50);
            lblStaffCount.TabIndex = 1;
            lblStaffCount.Text = "\t0";
            lblStaffCount.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // lblStaffTitle
            // 
            lblStaffTitle.Font = new Font("Segoe UI", 11F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblStaffTitle.ForeColor = Color.DarkBlue;
            lblStaffTitle.Location = new Point(6, 15);
            lblStaffTitle.Name = "lblStaffTitle";
            lblStaffTitle.Size = new Size(200, 35);
            lblStaffTitle.TabIndex = 0;
            lblStaffTitle.Text = "\tTotal Staff";
            lblStaffTitle.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // lblQuickAccess
            // 
            lblQuickAccess.Font = new Font("Segoe UI", 16F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblQuickAccess.ForeColor = Color.DarkBlue;
            lblQuickAccess.Location = new Point(30, 320);
            lblQuickAccess.Name = "lblQuickAccess";
            lblQuickAccess.Size = new Size(920, 40);
            lblQuickAccess.TabIndex = 5;
            lblQuickAccess.Text = "\tQuick Access";
            lblQuickAccess.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // btnUsers
            // 
            btnUsers.BackColor = Color.LightBlue;
            btnUsers.Font = new Font("Segoe UI", 10F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnUsers.ForeColor = Color.DarkBlue;
            btnUsers.Location = new Point(30, 375);
            btnUsers.Name = "btnUsers";
            btnUsers.Size = new Size(200, 50);
            btnUsers.TabIndex = 6;
            btnUsers.Text = "User Management";
            btnUsers.UseVisualStyleBackColor = false;
            // 
            // btnComplaints
            // 
            btnComplaints.BackColor = Color.LightBlue;
            btnComplaints.Font = new Font("Segoe UI", 10F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnComplaints.ForeColor = Color.DarkBlue;
            btnComplaints.Location = new Point(270, 375);
            btnComplaints.Name = "btnComplaints";
            btnComplaints.Size = new Size(200, 50);
            btnComplaints.TabIndex = 7;
            btnComplaints.Text = "Complaints";
            btnComplaints.UseVisualStyleBackColor = false;
            // 
            // btnStaff
            // 
            btnStaff.BackColor = Color.LightBlue;
            btnStaff.Font = new Font("Segoe UI", 10F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnStaff.ForeColor = Color.DarkBlue;
            btnStaff.Location = new Point(510, 375);
            btnStaff.Name = "btnStaff";
            btnStaff.Size = new Size(200, 50);
            btnStaff.TabIndex = 8;
            btnStaff.Text = "\tStaff Management";
            btnStaff.UseVisualStyleBackColor = false;
            // 
            // btnCategories
            // 
            btnCategories.BackColor = Color.LightBlue;
            btnCategories.Font = new Font("Segoe UI", 10F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnCategories.ForeColor = Color.DarkBlue;
            btnCategories.Location = new Point(750, 375);
            btnCategories.Name = "btnCategories";
            btnCategories.Size = new Size(200, 50);
            btnCategories.TabIndex = 9;
            btnCategories.Text = "Categories";
            btnCategories.UseVisualStyleBackColor = false;
            // 
            // btnStatuses
            // 
            btnStatuses.BackColor = Color.LightBlue;
            btnStatuses.Font = new Font("Segoe UI", 10F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnStatuses.ForeColor = Color.DarkBlue;
            btnStatuses.Location = new Point(30, 445);
            btnStatuses.Name = "btnStatuses";
            btnStatuses.Size = new Size(200, 50);
            btnStatuses.TabIndex = 10;
            btnStatuses.Text = "Statuses";
            btnStatuses.UseVisualStyleBackColor = false;
            // 
            // btnPriorities
            // 
            btnPriorities.BackColor = Color.LightBlue;
            btnPriorities.Font = new Font("Segoe UI", 10F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnPriorities.ForeColor = Color.DarkBlue;
            btnPriorities.Location = new Point(270, 445);
            btnPriorities.Name = "btnPriorities";
            btnPriorities.Size = new Size(200, 50);
            btnPriorities.TabIndex = 11;
            btnPriorities.Text = "Priorities";
            btnPriorities.UseVisualStyleBackColor = false;
            // 
            // btnAssignments
            // 
            btnAssignments.BackColor = Color.LightBlue;
            btnAssignments.Font = new Font("Segoe UI", 10F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnAssignments.ForeColor = Color.DarkBlue;
            btnAssignments.Location = new Point(510, 445);
            btnAssignments.Name = "btnAssignments";
            btnAssignments.Size = new Size(200, 50);
            btnAssignments.TabIndex = 12;
            btnAssignments.Text = "Assignments";
            btnAssignments.UseVisualStyleBackColor = false;
            // 
            // btnHistory
            // 
            btnHistory.BackColor = Color.LightBlue;
            btnHistory.Font = new Font("Segoe UI", 10F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnHistory.ForeColor = Color.DarkBlue;
            btnHistory.Location = new Point(750, 445);
            btnHistory.Name = "btnHistory";
            btnHistory.Size = new Size(200, 50);
            btnHistory.TabIndex = 13;
            btnHistory.Text = "Complaint History";
            btnHistory.UseVisualStyleBackColor = false;
            // 
            // DashboardForm
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(978, 594);
            Controls.Add(btnHistory);
            Controls.Add(btnAssignments);
            Controls.Add(btnPriorities);
            Controls.Add(btnStatuses);
            Controls.Add(btnCategories);
            Controls.Add(btnStaff);
            Controls.Add(btnComplaints);
            Controls.Add(btnUsers);
            Controls.Add(lblQuickAccess);
            Controls.Add(pnlStaff);
            Controls.Add(pnlResolved);
            Controls.Add(pnlPending);
            Controls.Add(pnlTotal);
            Controls.Add(pnlHeader);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            Name = "DashboardForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Complaint Management System";
            pnlHeader.ResumeLayout(false);
            pnlTotal.ResumeLayout(false);
            pnlPending.ResumeLayout(false);
            pnlResolved.ResumeLayout(false);
            pnlStaff.ResumeLayout(false);
            ResumeLayout(false);
        }

        #endregion

        private Panel pnlHeader;
        private Label lblDashboardTitle;
        private Panel pnlTotal;
        private Panel pnlPending;
        private Panel pnlResolved;
        private Panel pnlStaff;
        private Label lblTotalCount;
        private Label lblTotalTitle;
        private Label lblPendingCount;
        private Label lblPendingTitle;
        private Label lblResolvedCount;
        private Label lblResolvedTitle;
        private Label lblStaffCount;
        private Label lblStaffTitle;
        private Label lblQuickAccess;
        private Button btnUsers;
        private Button btnComplaints;
        private Button btnStaff;
        private Button btnCategories;
        private Button btnStatuses;
        private Button btnPriorities;
        private Button btnAssignments;
        private Button btnHistory;
    }
}
