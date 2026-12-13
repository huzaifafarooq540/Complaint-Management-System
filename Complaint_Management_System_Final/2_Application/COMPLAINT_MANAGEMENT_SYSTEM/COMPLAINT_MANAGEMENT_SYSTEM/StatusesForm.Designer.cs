namespace COMPLAINT_MANAGEMENT_SYSTEM
{
    partial class StatusesForm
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
            pnlStatusInfo = new Panel();
            cmbActive = new ComboBox();
            txtDescription = new TextBox();
            txtStatusName = new TextBox();
            txtStatusID = new TextBox();
            lblActive = new Label();
            lblDescription = new Label();
            lblStatusName = new Label();
            lblStatusID = new Label();
            btnInsert = new Button();
            btnView = new Button();
            btnUpdate = new Button();
            btnDelete = new Button();
            btnSearch = new Button();
            btnClear = new Button();
            dgvStatuses = new DataGridView();
            colStatusID = new DataGridViewTextBoxColumn();
            colStatusName = new DataGridViewTextBoxColumn();
            colDescription = new DataGridViewTextBoxColumn();
            colActive = new DataGridViewTextBoxColumn();
            pnlHeader.SuspendLayout();
            pnlStatusInfo.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvStatuses).BeginInit();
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
            lblTitle.Location = new Point(0, 0);
            lblTitle.Name = "lblTitle";
            lblTitle.Size = new Size(984, 80);
            lblTitle.TabIndex = 0;
            lblTitle.Text = "Status Management";
            lblTitle.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // pnlStatusInfo
            // 
            pnlStatusInfo.BorderStyle = BorderStyle.FixedSingle;
            pnlStatusInfo.Controls.Add(cmbActive);
            pnlStatusInfo.Controls.Add(txtDescription);
            pnlStatusInfo.Controls.Add(txtStatusName);
            pnlStatusInfo.Controls.Add(txtStatusID);
            pnlStatusInfo.Controls.Add(lblActive);
            pnlStatusInfo.Controls.Add(lblDescription);
            pnlStatusInfo.Controls.Add(lblStatusName);
            pnlStatusInfo.Controls.Add(lblStatusID);
            pnlStatusInfo.ForeColor = Color.Black;
            pnlStatusInfo.Location = new Point(30, 110);
            pnlStatusInfo.Name = "pnlStatusInfo";
            pnlStatusInfo.Size = new Size(920, 300);
            pnlStatusInfo.TabIndex = 1;
            // 
            // cmbActive
            // 
            cmbActive.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbActive.Font = new Font("Segoe UI", 11F, FontStyle.Regular, GraphicsUnit.Point, 0);
            cmbActive.FormattingEnabled = true;
            cmbActive.Location = new Point(600, 175);
            cmbActive.Name = "cmbActive";
            cmbActive.Size = new Size(260, 38);
            cmbActive.TabIndex = 7;
            // 
            // txtDescription
            // 
            txtDescription.Font = new Font("Segoe UI", 11F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtDescription.Location = new Point(600, 30);
            txtDescription.Multiline = true;
            txtDescription.Name = "txtDescription";
            txtDescription.ScrollBars = ScrollBars.Vertical;
            txtDescription.Size = new Size(260, 120);
            txtDescription.TabIndex = 6;
            // 
            // txtStatusName
            // 
            txtStatusName.Font = new Font("Segoe UI", 11F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtStatusName.Location = new Point(175, 100);
            txtStatusName.Name = "txtStatusName";
            txtStatusName.Size = new Size(260, 37);
            txtStatusName.TabIndex = 5;
            // 
            // txtStatusID
            // 
            txtStatusID.Font = new Font("Segoe UI", 11F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtStatusID.Location = new Point(175, 30);
            txtStatusID.Name = "txtStatusID";
            txtStatusID.Size = new Size(260, 37);
            txtStatusID.TabIndex = 4;
            // 
            // lblActive
            // 
            lblActive.AutoSize = true;
            lblActive.Font = new Font("Segoe UI", 11F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblActive.Location = new Point(470, 180);
            lblActive.Name = "lblActive";
            lblActive.Size = new Size(77, 30);
            lblActive.TabIndex = 3;
            lblActive.Text = "Active:";
            // 
            // lblDescription
            // 
            lblDescription.AutoSize = true;
            lblDescription.Font = new Font("Segoe UI", 11F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblDescription.Location = new Point(470, 35);
            lblDescription.Name = "lblDescription";
            lblDescription.Size = new Size(127, 30);
            lblDescription.TabIndex = 2;
            lblDescription.Text = "Description:";
            // 
            // lblStatusName
            // 
            lblStatusName.AutoSize = true;
            lblStatusName.Font = new Font("Segoe UI", 11F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblStatusName.Location = new Point(25, 100);
            lblStatusName.Name = "lblStatusName";
            lblStatusName.Size = new Size(139, 30);
            lblStatusName.TabIndex = 1;
            lblStatusName.Text = "Status Name:";
            // 
            // lblStatusID
            // 
            lblStatusID.AutoSize = true;
            lblStatusID.Font = new Font("Segoe UI", 11F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblStatusID.Location = new Point(25, 35);
            lblStatusID.Name = "lblStatusID";
            lblStatusID.Size = new Size(102, 30);
            lblStatusID.TabIndex = 0;
            lblStatusID.Text = "\tStatus ID:";
            // 
            // btnInsert
            // 
            btnInsert.BackColor = Color.LightBlue;
            btnInsert.Font = new Font("Segoe UI", 10F, FontStyle.Regular, GraphicsUnit.Point, 0);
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
            btnUpdate.Font = new Font("Segoe UI", 10F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnUpdate.Location = new Point(340, 430);
            btnUpdate.Name = "btnUpdate";
            btnUpdate.Size = new Size(145, 45);
            btnUpdate.TabIndex = 4;
            btnUpdate.Text = "Update";
            btnUpdate.UseVisualStyleBackColor = false;
            // 
            // btnDelete
            // 
            btnDelete.BackColor = Color.LightGray;
            btnDelete.Font = new Font("Segoe UI", 10F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnDelete.Location = new Point(495, 430);
            btnDelete.Name = "btnDelete";
            btnDelete.Size = new Size(140, 45);
            btnDelete.TabIndex = 5;
            btnDelete.Text = "Delete";
            btnDelete.UseVisualStyleBackColor = false;
            // 
            // btnSearch
            // 
            btnSearch.BackColor = Color.LightBlue;
            btnSearch.Font = new Font("Segoe UI", 10F, FontStyle.Regular, GraphicsUnit.Point, 0);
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
            btnClear.Font = new Font("Segoe UI", 10F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnClear.Location = new Point(805, 430);
            btnClear.Name = "btnClear";
            btnClear.Size = new Size(140, 45);
            btnClear.TabIndex = 7;
            btnClear.Text = "Clear";
            btnClear.UseVisualStyleBackColor = false;
            // 
            // dgvStatuses
            // 
            dgvStatuses.AllowUserToAddRows = false;
            dgvStatuses.AllowUserToDeleteRows = false;
            dgvStatuses.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvStatuses.BackgroundColor = Color.White;
            dgvStatuses.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvStatuses.Columns.AddRange(new DataGridViewColumn[] { colStatusID, colStatusName, colDescription, colActive });
            dgvStatuses.Location = new Point(30, 510);
            dgvStatuses.MultiSelect = false;
            dgvStatuses.Name = "dgvStatuses";
            dgvStatuses.ReadOnly = true;
            dgvStatuses.RowHeadersVisible = false;
            dgvStatuses.RowHeadersWidth = 62;
            dgvStatuses.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvStatuses.Size = new Size(920, 150);
            dgvStatuses.TabIndex = 8;
            // 
            // colStatusID
            // 
            colStatusID.HeaderText = "Status ID";
            colStatusID.MinimumWidth = 8;
            colStatusID.Name = "colStatusID";
            colStatusID.ReadOnly = true;
            // 
            // colStatusName
            // 
            colStatusName.HeaderText = "Status Name";
            colStatusName.MinimumWidth = 8;
            colStatusName.Name = "colStatusName";
            colStatusName.ReadOnly = true;
            // 
            // colDescription
            // 
            colDescription.HeaderText = "Description";
            colDescription.MinimumWidth = 8;
            colDescription.Name = "colDescription";
            colDescription.ReadOnly = true;
            // 
            // colActive
            // 
            colActive.HeaderText = "Active Status";
            colActive.MinimumWidth = 8;
            colActive.Name = "colActive";
            colActive.ReadOnly = true;
            // 
            // StatusesForm
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(978, 644);
            Controls.Add(dgvStatuses);
            Controls.Add(btnClear);
            Controls.Add(btnSearch);
            Controls.Add(btnDelete);
            Controls.Add(btnUpdate);
            Controls.Add(btnView);
            Controls.Add(btnInsert);
            Controls.Add(pnlStatusInfo);
            Controls.Add(pnlHeader);
            ForeColor = Color.DarkBlue;
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            Name = "StatusesForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Statuses Management";
            pnlHeader.ResumeLayout(false);
            pnlStatusInfo.ResumeLayout(false);
            pnlStatusInfo.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgvStatuses).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private Panel pnlHeader;
        private Label lblTitle;
        private Panel pnlStatusInfo;
        private Label lblActive;
        private Label lblDescription;
        private Label lblStatusName;
        private Label lblStatusID;
        private ComboBox cmbActive;
        private TextBox txtDescription;
        private TextBox txtStatusName;
        private TextBox txtStatusID;
        private Button btnInsert;
        private Button btnView;
        private Button btnUpdate;
        private Button btnDelete;
        private Button btnSearch;
        private Button btnClear;
        private DataGridView dgvStatuses;
        private DataGridViewTextBoxColumn colStatusID;
        private DataGridViewTextBoxColumn colStatusName;
        private DataGridViewTextBoxColumn colDescription;
        private DataGridViewTextBoxColumn colActive;
    }
}