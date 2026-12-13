namespace COMPLAINT_MANAGEMENT_SYSTEM
{
    partial class PrioritiesForm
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
            pnlPriorityInfo = new Panel();
            cmbActive = new ComboBox();
            txtDescription = new TextBox();
            txtLevel = new TextBox();
            txtPriorityName = new TextBox();
            txtPriorityID = new TextBox();
            lblActive = new Label();
            lblDescription = new Label();
            lblLevel = new Label();
            lblPriorityName = new Label();
            lblPriorityID = new Label();
            btnInsert = new Button();
            btnView = new Button();
            btnUpdate = new Button();
            btnDelete = new Button();
            btnSearch = new Button();
            btnClear = new Button();
            dgvPriorities = new DataGridView();
            colPriorityID = new DataGridViewTextBoxColumn();
            colPriorityName = new DataGridViewTextBoxColumn();
            colLevel = new DataGridViewTextBoxColumn();
            colDescription = new DataGridViewTextBoxColumn();
            colActive = new DataGridViewTextBoxColumn();
            pnlHeader.SuspendLayout();
            pnlPriorityInfo.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvPriorities).BeginInit();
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
            lblTitle.Text = "Priority Management";
            lblTitle.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // pnlPriorityInfo
            // 
            pnlPriorityInfo.BorderStyle = BorderStyle.FixedSingle;
            pnlPriorityInfo.Controls.Add(cmbActive);
            pnlPriorityInfo.Controls.Add(txtDescription);
            pnlPriorityInfo.Controls.Add(txtLevel);
            pnlPriorityInfo.Controls.Add(txtPriorityName);
            pnlPriorityInfo.Controls.Add(txtPriorityID);
            pnlPriorityInfo.Controls.Add(lblActive);
            pnlPriorityInfo.Controls.Add(lblDescription);
            pnlPriorityInfo.Controls.Add(lblLevel);
            pnlPriorityInfo.Controls.Add(lblPriorityName);
            pnlPriorityInfo.Controls.Add(lblPriorityID);
            pnlPriorityInfo.Location = new Point(30, 110);
            pnlPriorityInfo.Name = "pnlPriorityInfo";
            pnlPriorityInfo.Size = new Size(920, 300);
            pnlPriorityInfo.TabIndex = 1;
            // 
            // cmbActive
            // 
            cmbActive.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbActive.Font = new Font("Segoe UI", 11F, FontStyle.Regular, GraphicsUnit.Point, 0);
            cmbActive.FormattingEnabled = true;
            cmbActive.Location = new Point(600, 175);
            cmbActive.Name = "cmbActive";
            cmbActive.Size = new Size(260, 38);
            cmbActive.TabIndex = 9;
            // 
            // txtDescription
            // 
            txtDescription.Font = new Font("Segoe UI", 11F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtDescription.Location = new Point(600, 30);
            txtDescription.Multiline = true;
            txtDescription.Name = "txtDescription";
            txtDescription.ScrollBars = ScrollBars.Vertical;
            txtDescription.Size = new Size(260, 120);
            txtDescription.TabIndex = 8;
            // 
            // txtLevel
            // 
            txtLevel.Font = new Font("Segoe UI", 11F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtLevel.Location = new Point(175, 160);
            txtLevel.Name = "txtLevel";
            txtLevel.Size = new Size(260, 37);
            txtLevel.TabIndex = 7;
            // 
            // txtPriorityName
            // 
            txtPriorityName.Font = new Font("Segoe UI", 11F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtPriorityName.Location = new Point(175, 95);
            txtPriorityName.Name = "txtPriorityName";
            txtPriorityName.Size = new Size(260, 37);
            txtPriorityName.TabIndex = 6;
            // 
            // txtPriorityID
            // 
            txtPriorityID.Font = new Font("Segoe UI", 11F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtPriorityID.Location = new Point(175, 30);
            txtPriorityID.Name = "txtPriorityID";
            txtPriorityID.Size = new Size(260, 37);
            txtPriorityID.TabIndex = 5;
            // 
            // lblActive
            // 
            lblActive.AutoSize = true;
            lblActive.Font = new Font("Segoe UI", 11F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblActive.Location = new Point(470, 180);
            lblActive.Name = "lblActive";
            lblActive.Size = new Size(77, 30);
            lblActive.TabIndex = 4;
            lblActive.Text = "Active:";
            // 
            // lblDescription
            // 
            lblDescription.AutoSize = true;
            lblDescription.Font = new Font("Segoe UI", 11F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblDescription.Location = new Point(470, 35);
            lblDescription.Name = "lblDescription";
            lblDescription.Size = new Size(127, 30);
            lblDescription.TabIndex = 3;
            lblDescription.Text = "Description:";
            // 
            // lblLevel
            // 
            lblLevel.AutoSize = true;
            lblLevel.Font = new Font("Segoe UI", 11F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblLevel.Location = new Point(25, 165);
            lblLevel.Name = "lblLevel";
            lblLevel.Size = new Size(68, 30);
            lblLevel.TabIndex = 2;
            lblLevel.Text = "Level:";
            // 
            // lblPriorityName
            // 
            lblPriorityName.AutoSize = true;
            lblPriorityName.Font = new Font("Segoe UI", 11F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblPriorityName.Location = new Point(25, 100);
            lblPriorityName.Name = "lblPriorityName";
            lblPriorityName.Size = new Size(151, 30);
            lblPriorityName.TabIndex = 1;
            lblPriorityName.Text = "Priority Name:";
            // 
            // lblPriorityID
            // 
            lblPriorityID.AutoSize = true;
            lblPriorityID.Font = new Font("Segoe UI", 11F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblPriorityID.Location = new Point(25, 35);
            lblPriorityID.Name = "lblPriorityID";
            lblPriorityID.Size = new Size(114, 30);
            lblPriorityID.TabIndex = 0;
            lblPriorityID.Text = "Priority ID:";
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
            btnUpdate.Font = new Font("Segoe UI", 10F, FontStyle.Regular, GraphicsUnit.Point, 0);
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
            btnDelete.Font = new Font("Segoe UI", 10F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnDelete.ForeColor = Color.DarkBlue;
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
            btnClear.Font = new Font("Segoe UI", 10F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnClear.ForeColor = Color.DarkBlue;
            btnClear.Location = new Point(805, 430);
            btnClear.Name = "btnClear";
            btnClear.Size = new Size(140, 45);
            btnClear.TabIndex = 7;
            btnClear.Text = "Clear";
            btnClear.UseVisualStyleBackColor = false;
            // 
            // dgvPriorities
            // 
            dgvPriorities.AllowUserToAddRows = false;
            dgvPriorities.AllowUserToDeleteRows = false;
            dgvPriorities.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvPriorities.BackgroundColor = Color.White;
            dgvPriorities.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvPriorities.Columns.AddRange(new DataGridViewColumn[] { colPriorityID, colPriorityName, colLevel, colDescription, colActive });
            dgvPriorities.GridColor = Color.Black;
            dgvPriorities.Location = new Point(30, 510);
            dgvPriorities.MultiSelect = false;
            dgvPriorities.Name = "dgvPriorities";
            dgvPriorities.ReadOnly = true;
            dgvPriorities.RowHeadersVisible = false;
            dgvPriorities.RowHeadersWidth = 62;
            dgvPriorities.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvPriorities.Size = new Size(920, 150);
            dgvPriorities.TabIndex = 8;
            // 
            // colPriorityID
            // 
            colPriorityID.HeaderText = "Priority ID";
            colPriorityID.MinimumWidth = 8;
            colPriorityID.Name = "colPriorityID";
            colPriorityID.ReadOnly = true;
            // 
            // colPriorityName
            // 
            colPriorityName.HeaderText = "Priority Name";
            colPriorityName.MinimumWidth = 8;
            colPriorityName.Name = "colPriorityName";
            colPriorityName.ReadOnly = true;
            // 
            // colLevel
            // 
            colLevel.HeaderText = "Level";
            colLevel.MinimumWidth = 8;
            colLevel.Name = "colLevel";
            colLevel.ReadOnly = true;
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
            colActive.HeaderText = "Active";
            colActive.MinimumWidth = 8;
            colActive.Name = "colActive";
            colActive.ReadOnly = true;
            // 
            // PrioritiesForm
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(978, 644);
            Controls.Add(dgvPriorities);
            Controls.Add(btnClear);
            Controls.Add(btnSearch);
            Controls.Add(btnDelete);
            Controls.Add(btnUpdate);
            Controls.Add(btnView);
            Controls.Add(btnInsert);
            Controls.Add(pnlPriorityInfo);
            Controls.Add(pnlHeader);
            MaximizeBox = false;
            Name = "PrioritiesForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "\tPriority Management";
            pnlHeader.ResumeLayout(false);
            pnlPriorityInfo.ResumeLayout(false);
            pnlPriorityInfo.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgvPriorities).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private Panel pnlHeader;
        private Label lblTitle;
        private Panel pnlPriorityInfo;
        private ComboBox cmbActive;
        private TextBox txtDescription;
        private TextBox txtLevel;
        private TextBox txtPriorityName;
        private TextBox txtPriorityID;
        private Label lblActive;
        private Label lblDescription;
        private Label lblLevel;
        private Label lblPriorityName;
        private Label lblPriorityID;
        private Button btnInsert;
        private Button btnView;
        private Button btnUpdate;
        private Button btnDelete;
        private Button btnSearch;
        private Button btnClear;
        private DataGridView dgvPriorities;
        private DataGridViewTextBoxColumn colPriorityID;
        private DataGridViewTextBoxColumn colPriorityName;
        private DataGridViewTextBoxColumn colLevel;
        private DataGridViewTextBoxColumn colDescription;
        private DataGridViewTextBoxColumn colActive;
    }
}