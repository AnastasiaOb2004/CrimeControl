namespace CrimeControl.Forms
{
    partial class ManageAppUsersForm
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
            components = new System.ComponentModel.Container();
            DataGridViewCellStyle dataGridViewCellStyle1 = new DataGridViewCellStyle();
            CrimesDataGrid = new DataGridView();
            appUserBindingSource = new BindingSource(components);
            TitleLabel = new Label();
            AddBtn = new Button();
            DeleteBtn = new Button();
            AppUserId = new DataGridViewTextBoxColumn();
            loginDataGridViewTextBoxColumn = new DataGridViewTextBoxColumn();
            passwordDataGridViewTextBoxColumn = new DataGridViewTextBoxColumn();
            isAdminDataGridViewCheckBoxColumn = new DataGridViewCheckBoxColumn();
            ((System.ComponentModel.ISupportInitialize)CrimesDataGrid).BeginInit();
            ((System.ComponentModel.ISupportInitialize)appUserBindingSource).BeginInit();
            SuspendLayout();
            // 
            // CrimesDataGrid
            // 
            CrimesDataGrid.AllowUserToAddRows = false;
            CrimesDataGrid.AllowUserToDeleteRows = false;
            CrimesDataGrid.AllowUserToResizeColumns = false;
            CrimesDataGrid.AllowUserToResizeRows = false;
            CrimesDataGrid.Anchor = AnchorStyles.Left | AnchorStyles.Right;
            CrimesDataGrid.AutoGenerateColumns = false;
            CrimesDataGrid.BackgroundColor = SystemColors.InactiveCaption;
            CrimesDataGrid.BorderStyle = BorderStyle.None;
            CrimesDataGrid.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
            dataGridViewCellStyle1.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle1.BackColor = SystemColors.MenuText;
            dataGridViewCellStyle1.Font = new Font("Segoe UI", 9F, FontStyle.Regular, GraphicsUnit.Point);
            dataGridViewCellStyle1.ForeColor = Color.FromArgb(224, 224, 224);
            dataGridViewCellStyle1.SelectionBackColor = SystemColors.Highlight;
            dataGridViewCellStyle1.SelectionForeColor = SystemColors.HighlightText;
            dataGridViewCellStyle1.WrapMode = DataGridViewTriState.True;
            CrimesDataGrid.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle1;
            CrimesDataGrid.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            CrimesDataGrid.Columns.AddRange(new DataGridViewColumn[] { AppUserId, loginDataGridViewTextBoxColumn, passwordDataGridViewTextBoxColumn, isAdminDataGridViewCheckBoxColumn });
            CrimesDataGrid.DataSource = appUserBindingSource;
            CrimesDataGrid.EditMode = DataGridViewEditMode.EditOnEnter;
            CrimesDataGrid.Location = new Point(0, 40);
            CrimesDataGrid.Name = "CrimesDataGrid";
            CrimesDataGrid.RowHeadersWidth = 51;
            CrimesDataGrid.Size = new Size(1007, 423);
            CrimesDataGrid.TabIndex = 0;
            // 
            // appUserBindingSource
            // 
            appUserBindingSource.DataSource = typeof(Models.AppUser);
            // 
            // TitleLabel
            // 
            TitleLabel.AutoSize = true;
            TitleLabel.Font = new Font("Microsoft Sans Serif", 16.2F, FontStyle.Bold, GraphicsUnit.Point);
            TitleLabel.Location = new Point(0, 5);
            TitleLabel.Margin = new Padding(0);
            TitleLabel.Name = "TitleLabel";
            TitleLabel.Size = new Size(116, 32);
            TitleLabel.TabIndex = 1;
            TitleLabel.Text = "USERS";
            // 
            // AddBtn
            // 
            AddBtn.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            AddBtn.Font = new Font("Segoe UI", 10F, FontStyle.Regular, GraphicsUnit.Point);
            AddBtn.Location = new Point(806, 4);
            AddBtn.Name = "AddBtn";
            AddBtn.Size = new Size(187, 30);
            AddBtn.TabIndex = 2;
            AddBtn.Text = "Add User";
            AddBtn.UseVisualStyleBackColor = true;
            AddBtn.Click += AddBtn_Click;
            // 
            // DeleteBtn
            // 
            DeleteBtn.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            DeleteBtn.Font = new Font("Segoe UI", 10F, FontStyle.Regular, GraphicsUnit.Point);
            DeleteBtn.Location = new Point(613, 4);
            DeleteBtn.Name = "DeleteBtn";
            DeleteBtn.Size = new Size(187, 30);
            DeleteBtn.TabIndex = 3;
            DeleteBtn.Text = "Delete User";
            DeleteBtn.UseVisualStyleBackColor = true;
            DeleteBtn.Click += DeleteBtn_Click;
            // 
            // AppUserId
            // 
            AppUserId.DataPropertyName = "AppUserId";
            AppUserId.HeaderText = "AppUserId";
            AppUserId.MinimumWidth = 6;
            AppUserId.Name = "AppUserId";
            AppUserId.ReadOnly = true;
            AppUserId.Width = 125;
            // 
            // loginDataGridViewTextBoxColumn
            // 
            loginDataGridViewTextBoxColumn.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
            loginDataGridViewTextBoxColumn.DataPropertyName = "Login";
            loginDataGridViewTextBoxColumn.HeaderText = "Login";
            loginDataGridViewTextBoxColumn.MinimumWidth = 6;
            loginDataGridViewTextBoxColumn.Name = "loginDataGridViewTextBoxColumn";
            // 
            // passwordDataGridViewTextBoxColumn
            // 
            passwordDataGridViewTextBoxColumn.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
            passwordDataGridViewTextBoxColumn.DataPropertyName = "Password";
            passwordDataGridViewTextBoxColumn.HeaderText = "Password";
            passwordDataGridViewTextBoxColumn.MinimumWidth = 6;
            passwordDataGridViewTextBoxColumn.Name = "passwordDataGridViewTextBoxColumn";
            // 
            // isAdminDataGridViewCheckBoxColumn
            // 
            isAdminDataGridViewCheckBoxColumn.DataPropertyName = "IsAdmin";
            isAdminDataGridViewCheckBoxColumn.HeaderText = "IsAdmin";
            isAdminDataGridViewCheckBoxColumn.MinimumWidth = 6;
            isAdminDataGridViewCheckBoxColumn.Name = "isAdminDataGridViewCheckBoxColumn";
            isAdminDataGridViewCheckBoxColumn.Width = 125;
            // 
            // ManageAppUsersForm
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.White;
            ClientSize = new Size(1005, 453);
            Controls.Add(DeleteBtn);
            Controls.Add(AddBtn);
            Controls.Add(TitleLabel);
            Controls.Add(CrimesDataGrid);
            DoubleBuffered = true;
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            Name = "ManageAppUsersForm";
            ShowIcon = false;
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Manage Users";
            Load += ManageCrimesForm_Load;
            ((System.ComponentModel.ISupportInitialize)CrimesDataGrid).EndInit();
            ((System.ComponentModel.ISupportInitialize)appUserBindingSource).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private DataGridView CrimesDataGrid;
        private Label TitleLabel;
        private Button AddBtn;
        private Button DeleteBtn;
        private BindingSource appUserBindingSource;
        private DataGridViewTextBoxColumn AppUserId;
        private DataGridViewTextBoxColumn loginDataGridViewTextBoxColumn;
        private DataGridViewTextBoxColumn passwordDataGridViewTextBoxColumn;
        private DataGridViewCheckBoxColumn isAdminDataGridViewCheckBoxColumn;
    }
}