namespace COMPLAINT_MANAGEMENT_SYSTEM
{
    partial class CategoriesForm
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
            pnlCategoryInfo = new Panel();
            cmbActive = new ComboBox();
            txtDescription = new TextBox();
            txtCategoryName = new TextBox();
            txtCategoryID = new TextBox();
            lblActive = new Label();
            lblCategoryName = new Label();
            lblDescription = new Label();
            lblCategoryID = new Label();
            btnInsert = new Button();
            btnView = new Button();
            btnUpdate = new Button();
            btnDelete = new Button();
            btnSearch = new Button();
            btnClear = new Button();
            dgvCategories = new DataGridView();
            colCategoryID = new DataGridViewTextBoxColumn();
            colCategoryName = new DataGridViewTextBoxColumn();
            colDescription = new DataGridViewTextBoxColumn();
            colActive = new DataGridViewTextBoxColumn();
            pnlHeader.SuspendLayout();
            pnlCategoryInfo.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvCategories).BeginInit();
            SuspendLayout();
            // 
            // pnlHeader
            // 
            pnlHeader.BackColor = Color.LightBlue;
            pnlHeader.Controls.Add(lblTitle);
            pnlHeader.Font = new Font("Segoe UI", 22F, FontStyle.Bold, GraphicsUnit.Point, 0);
            pnlHeader.ForeColor = Color.DarkBlue;
            pnlHeader.Location = new Point(0, 0);
            pnlHeader.Name = "pnlHeader";
            pnlHeader.Size = new Size(984, 80);
            pnlHeader.TabIndex = 0;
            // 
            // lblTitle
            // 
            lblTitle.Location = new Point(0, 0);
            lblTitle.Name = "lblTitle";
            lblTitle.Size = new Size(984, 80);
            lblTitle.TabIndex = 0;
            lblTitle.Text = "Category Management";
            lblTitle.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // pnlCategoryInfo
            // 
            pnlCategoryInfo.BorderStyle = BorderStyle.FixedSingle;
            pnlCategoryInfo.Controls.Add(cmbActive);
            pnlCategoryInfo.Controls.Add(txtDescription);
            pnlCategoryInfo.Controls.Add(txtCategoryName);
            pnlCategoryInfo.Controls.Add(txtCategoryID);
            pnlCategoryInfo.Controls.Add(lblActive);
            pnlCategoryInfo.Controls.Add(lblCategoryName);
            pnlCategoryInfo.Controls.Add(lblDescription);
            pnlCategoryInfo.Controls.Add(lblCategoryID);
            pnlCategoryInfo.Location = new Point(30, 110);
            pnlCategoryInfo.Name = "pnlCategoryInfo";
            pnlCategoryInfo.Size = new Size(920, 300);
            pnlCategoryInfo.TabIndex = 1;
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
            txtDescription.Location = new Point(600, 35);
            txtDescription.Multiline = true;
            txtDescription.Name = "txtDescription";
            txtDescription.ScrollBars = ScrollBars.Vertical;
            txtDescription.Size = new Size(260, 120);
            txtDescription.TabIndex = 6;
            // 
            // txtCategoryName
            // 
            txtCategoryName.Font = new Font("Segoe UI", 11F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtCategoryName.Location = new Point(200, 95);
            txtCategoryName.Name = "txtCategoryName";
            txtCategoryName.Size = new Size(235, 37);
            txtCategoryName.TabIndex = 5;
            // 
            // txtCategoryID
            // 
            txtCategoryID.Font = new Font("Segoe UI", 11F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtCategoryID.Location = new Point(175, 30);
            txtCategoryID.Name = "txtCategoryID";
            txtCategoryID.Size = new Size(260, 37);
            txtCategoryID.TabIndex = 4;
            // 
            // lblActive
            // 
            lblActive.AutoSize = true;
            lblActive.Font = new Font("Segoe UI", 11F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblActive.Location = new Point(475, 180);
            lblActive.Name = "lblActive";
            lblActive.Size = new Size(77, 30);
            lblActive.TabIndex = 3;
            lblActive.Text = "Active:";
            // 
            // lblCategoryName
            // 
            lblCategoryName.AutoSize = true;
            lblCategoryName.Font = new Font("Segoe UI", 11F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblCategoryName.Location = new Point(25, 100);
            lblCategoryName.Name = "lblCategoryName";
            lblCategoryName.Size = new Size(171, 30);
            lblCategoryName.TabIndex = 2;
            lblCategoryName.Text = "Category Name:";
            // 
            // lblDescription
            // 
            lblDescription.AutoSize = true;
            lblDescription.Font = new Font("Segoe UI", 11F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblDescription.Location = new Point(470, 35);
            lblDescription.Name = "lblDescription";
            lblDescription.Size = new Size(127, 30);
            lblDescription.TabIndex = 1;
            lblDescription.Text = "Description:";
            // 
            // lblCategoryID
            // 
            lblCategoryID.AutoSize = true;
            lblCategoryID.Font = new Font("Segoe UI", 11F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblCategoryID.Location = new Point(25, 35);
            lblCategoryID.Name = "lblCategoryID";
            lblCategoryID.Size = new Size(134, 30);
            lblCategoryID.TabIndex = 0;
            lblCategoryID.Text = "Category ID:";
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
            // dgvCategories
            // 
            dgvCategories.AllowUserToAddRows = false;
            dgvCategories.AllowUserToDeleteRows = false;
            dgvCategories.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvCategories.BackgroundColor = Color.White;
            dgvCategories.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvCategories.Columns.AddRange(new DataGridViewColumn[] { colCategoryID, colCategoryName, colDescription, colActive });
            dgvCategories.Location = new Point(30, 510);
            dgvCategories.MultiSelect = false;
            dgvCategories.Name = "dgvCategories";
            dgvCategories.ReadOnly = true;
            dgvCategories.RowHeadersVisible = false;
            dgvCategories.RowHeadersWidth = 62;
            dgvCategories.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvCategories.Size = new Size(920, 150);
            dgvCategories.TabIndex = 8;
            // 
            // colCategoryID
            // 
            colCategoryID.HeaderText = "Category ID";
            colCategoryID.MinimumWidth = 8;
            colCategoryID.Name = "colCategoryID";
            colCategoryID.ReadOnly = true;
            // 
            // colCategoryName
            // 
            colCategoryName.HeaderText = "Category Name";
            colCategoryName.MinimumWidth = 8;
            colCategoryName.Name = "colCategoryName";
            colCategoryName.ReadOnly = true;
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
            // CategoriesForm
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(978, 644);
            Controls.Add(dgvCategories);
            Controls.Add(btnClear);
            Controls.Add(btnSearch);
            Controls.Add(btnDelete);
            Controls.Add(btnUpdate);
            Controls.Add(btnView);
            Controls.Add(btnInsert);
            Controls.Add(pnlCategoryInfo);
            Controls.Add(pnlHeader);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            Name = "CategoriesForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Categories Management";
            pnlHeader.ResumeLayout(false);
            pnlCategoryInfo.ResumeLayout(false);
            pnlCategoryInfo.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgvCategories).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private Panel pnlHeader;
        private Label lblTitle;
        private Panel pnlCategoryInfo;
        private ComboBox cmbActive;
        private TextBox txtDescription;
        private TextBox txtCategoryName;
        private TextBox txtCategoryID;
        private Label lblActive;
        private Label lblCategoryName;
        private Label lblDescription;
        private Label lblCategoryID;
        private Button btnInsert;
        private Button btnView;
        private Button btnUpdate;
        private Button btnDelete;
        private Button btnSearch;
        private Button btnClear;
        private DataGridView dgvCategories;
        private DataGridViewTextBoxColumn colCategoryID;
        private DataGridViewTextBoxColumn colCategoryName;
        private DataGridViewTextBoxColumn colDescription;
        private DataGridViewTextBoxColumn colActive;
    }
}