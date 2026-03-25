namespace CrimeControl.Forms
{
    partial class CriminalPersonManagement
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
            personCriminalBindingSource4 = new BindingSource(components);
            personCriminalBindingSource2 = new BindingSource(components);
            personCriminalBindingSource = new BindingSource(components);
            TitleLabel = new Label();
            AddBtn = new Button();
            DeleteBtn = new Button();
            filterBox = new ComboBox();
            label1 = new Label();
            personCriminalBindingSource1 = new BindingSource(components);
            personCriminalBindingSource3 = new BindingSource(components);
            showImageBtn = new Button();
            idCriminalDataGridViewTextBoxColumn = new DataGridViewTextBoxColumn();
            firstNameDataGridViewTextBoxColumn = new DataGridViewTextBoxColumn();
            lastNameDataGridViewTextBoxColumn = new DataGridViewTextBoxColumn();
            nickNameDataGridViewTextBoxColumn = new DataGridViewTextBoxColumn();
            heightDataGridViewTextBoxColumn = new DataGridViewTextBoxColumn();
            hairColorDataGridViewTextBoxColumn = new DataGridViewTextBoxColumn();
            eyeColorDataGridViewTextBoxColumn = new DataGridViewTextBoxColumn();
            specialInfoDataGridViewTextBoxColumn = new DataGridViewTextBoxColumn();
            citizenshipDataGridViewTextBoxColumn = new DataGridViewTextBoxColumn();
            birthDateDataGridViewTextBoxColumn = new DataGridViewTextBoxColumn();
            birthPlaceDataGridViewTextBoxColumn = new DataGridViewTextBoxColumn();
            lastLocationDataGridViewTextBoxColumn = new DataGridViewTextBoxColumn();
            languagesDataGridViewTextBoxColumn = new DataGridViewTextBoxColumn();
            criminalProfessionDataGridViewTextBoxColumn = new DataGridViewTextBoxColumn();
            isDeadDataGridViewCheckBoxColumn = new DataGridViewCheckBoxColumn();
            isArchiveDataGridViewCheckBoxColumn = new DataGridViewCheckBoxColumn();
            wantedDataGridViewCheckBoxColumn = new DataGridViewCheckBoxColumn();
            photoUrlDataGridViewTextBoxColumn = new DataGridViewTextBoxColumn();
            ((System.ComponentModel.ISupportInitialize)CrimesDataGrid).BeginInit();
            ((System.ComponentModel.ISupportInitialize)personCriminalBindingSource4).BeginInit();
            ((System.ComponentModel.ISupportInitialize)personCriminalBindingSource2).BeginInit();
            ((System.ComponentModel.ISupportInitialize)personCriminalBindingSource).BeginInit();
            ((System.ComponentModel.ISupportInitialize)personCriminalBindingSource1).BeginInit();
            ((System.ComponentModel.ISupportInitialize)personCriminalBindingSource3).BeginInit();
            SuspendLayout();
            // 
            // CrimesDataGrid
            // 
            CrimesDataGrid.AllowUserToAddRows = false;
            CrimesDataGrid.AllowUserToDeleteRows = false;
            CrimesDataGrid.AllowUserToResizeColumns = false;
            CrimesDataGrid.AllowUserToResizeRows = false;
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
            CrimesDataGrid.Columns.AddRange(new DataGridViewColumn[] { idCriminalDataGridViewTextBoxColumn, firstNameDataGridViewTextBoxColumn, lastNameDataGridViewTextBoxColumn, nickNameDataGridViewTextBoxColumn, heightDataGridViewTextBoxColumn, hairColorDataGridViewTextBoxColumn, eyeColorDataGridViewTextBoxColumn, specialInfoDataGridViewTextBoxColumn, citizenshipDataGridViewTextBoxColumn, birthDateDataGridViewTextBoxColumn, birthPlaceDataGridViewTextBoxColumn, lastLocationDataGridViewTextBoxColumn, languagesDataGridViewTextBoxColumn, criminalProfessionDataGridViewTextBoxColumn, isDeadDataGridViewCheckBoxColumn, isArchiveDataGridViewCheckBoxColumn, wantedDataGridViewCheckBoxColumn, photoUrlDataGridViewTextBoxColumn });
            CrimesDataGrid.DataSource = personCriminalBindingSource4;
            CrimesDataGrid.EditMode = DataGridViewEditMode.EditOnEnter;
            CrimesDataGrid.Location = new Point(6, 41);
            CrimesDataGrid.Name = "CrimesDataGrid";
            CrimesDataGrid.RowHeadersWidth = 51;
            CrimesDataGrid.Size = new Size(1464, 634);
            CrimesDataGrid.TabIndex = 0;
            // 
            // personCriminalBindingSource4
            // 
            personCriminalBindingSource4.DataSource = typeof(Models.PersonCriminal);
            // 
            // personCriminalBindingSource2
            // 
            personCriminalBindingSource2.DataSource = typeof(Models.PersonCriminal);
            // 
            // personCriminalBindingSource
            // 
            personCriminalBindingSource.DataSource = typeof(Models.PersonCriminal);
            // 
            // TitleLabel
            // 
            TitleLabel.AutoSize = true;
            TitleLabel.Font = new Font("Microsoft Sans Serif", 16.2F, FontStyle.Bold, GraphicsUnit.Point);
            TitleLabel.Location = new Point(0, 5);
            TitleLabel.Margin = new Padding(0);
            TitleLabel.Name = "TitleLabel";
            TitleLabel.Size = new Size(127, 32);
            TitleLabel.TabIndex = 1;
            TitleLabel.Text = "Criminal";
            // 
            // AddBtn
            // 
            AddBtn.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            AddBtn.Font = new Font("Segoe UI", 10F, FontStyle.Regular, GraphicsUnit.Point);
            AddBtn.Location = new Point(1275, 4);
            AddBtn.Name = "AddBtn";
            AddBtn.Size = new Size(187, 30);
            AddBtn.TabIndex = 2;
            AddBtn.Text = "Add Criminal";
            AddBtn.UseVisualStyleBackColor = true;
            AddBtn.Click += AddBtn_Click;
            // 
            // DeleteBtn
            // 
            DeleteBtn.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            DeleteBtn.Font = new Font("Segoe UI", 10F, FontStyle.Regular, GraphicsUnit.Point);
            DeleteBtn.Location = new Point(1082, 4);
            DeleteBtn.Name = "DeleteBtn";
            DeleteBtn.Size = new Size(187, 30);
            DeleteBtn.TabIndex = 3;
            DeleteBtn.Text = "Delete Criminal";
            DeleteBtn.UseVisualStyleBackColor = true;
            DeleteBtn.Click += DeleteBtn_Click;
            // 
            // filterBox
            // 
            filterBox.DropDownStyle = ComboBoxStyle.DropDownList;
            filterBox.FormattingEnabled = true;
            filterBox.Location = new Point(485, 4);
            filterBox.Name = "filterBox";
            filterBox.Size = new Size(188, 28);
            filterBox.TabIndex = 4;
            filterBox.SelectedIndexChanged += filterBox_SelectedIndexChanged;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Microsoft Sans Serif", 16.2F, FontStyle.Bold, GraphicsUnit.Point);
            label1.Location = new Point(389, 3);
            label1.Margin = new Padding(0);
            label1.Name = "label1";
            label1.Size = new Size(93, 32);
            label1.TabIndex = 5;
            label1.Text = "Filter:";
            // 
            // personCriminalBindingSource1
            // 
            personCriminalBindingSource1.DataSource = typeof(Models.PersonCriminal);
            // 
            // personCriminalBindingSource3
            // 
            personCriminalBindingSource3.DataSource = typeof(Models.PersonCriminal);
            // 
            // showImageBtn
            // 
            showImageBtn.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            showImageBtn.Font = new Font("Segoe UI", 10F, FontStyle.Regular, GraphicsUnit.Point);
            showImageBtn.Location = new Point(889, 4);
            showImageBtn.Name = "showImageBtn";
            showImageBtn.Size = new Size(187, 30);
            showImageBtn.TabIndex = 6;
            showImageBtn.Text = "Show Image";
            showImageBtn.UseVisualStyleBackColor = true;
            showImageBtn.Click += showImageBtn_Click;
            // 
            // idCriminalDataGridViewTextBoxColumn
            // 
            idCriminalDataGridViewTextBoxColumn.DataPropertyName = "IdCriminal";
            idCriminalDataGridViewTextBoxColumn.HeaderText = "IdCriminal";
            idCriminalDataGridViewTextBoxColumn.MinimumWidth = 6;
            idCriminalDataGridViewTextBoxColumn.Name = "idCriminalDataGridViewTextBoxColumn";
            idCriminalDataGridViewTextBoxColumn.ReadOnly = true;
            idCriminalDataGridViewTextBoxColumn.Width = 125;
            // 
            // firstNameDataGridViewTextBoxColumn
            // 
            firstNameDataGridViewTextBoxColumn.DataPropertyName = "FirstName";
            firstNameDataGridViewTextBoxColumn.HeaderText = "FirstName";
            firstNameDataGridViewTextBoxColumn.MinimumWidth = 6;
            firstNameDataGridViewTextBoxColumn.Name = "firstNameDataGridViewTextBoxColumn";
            firstNameDataGridViewTextBoxColumn.Width = 125;
            // 
            // lastNameDataGridViewTextBoxColumn
            // 
            lastNameDataGridViewTextBoxColumn.DataPropertyName = "LastName";
            lastNameDataGridViewTextBoxColumn.HeaderText = "LastName";
            lastNameDataGridViewTextBoxColumn.MinimumWidth = 6;
            lastNameDataGridViewTextBoxColumn.Name = "lastNameDataGridViewTextBoxColumn";
            lastNameDataGridViewTextBoxColumn.Width = 125;
            // 
            // nickNameDataGridViewTextBoxColumn
            // 
            nickNameDataGridViewTextBoxColumn.DataPropertyName = "NickName";
            nickNameDataGridViewTextBoxColumn.HeaderText = "NickName";
            nickNameDataGridViewTextBoxColumn.MinimumWidth = 6;
            nickNameDataGridViewTextBoxColumn.Name = "nickNameDataGridViewTextBoxColumn";
            nickNameDataGridViewTextBoxColumn.Width = 125;
            // 
            // heightDataGridViewTextBoxColumn
            // 
            heightDataGridViewTextBoxColumn.DataPropertyName = "Height";
            heightDataGridViewTextBoxColumn.HeaderText = "Height (cm)";
            heightDataGridViewTextBoxColumn.MinimumWidth = 6;
            heightDataGridViewTextBoxColumn.Name = "heightDataGridViewTextBoxColumn";
            heightDataGridViewTextBoxColumn.Width = 125;
            // 
            // hairColorDataGridViewTextBoxColumn
            // 
            hairColorDataGridViewTextBoxColumn.DataPropertyName = "HairColor";
            hairColorDataGridViewTextBoxColumn.HeaderText = "HairColor";
            hairColorDataGridViewTextBoxColumn.MinimumWidth = 6;
            hairColorDataGridViewTextBoxColumn.Name = "hairColorDataGridViewTextBoxColumn";
            hairColorDataGridViewTextBoxColumn.Width = 125;
            // 
            // eyeColorDataGridViewTextBoxColumn
            // 
            eyeColorDataGridViewTextBoxColumn.DataPropertyName = "EyeColor";
            eyeColorDataGridViewTextBoxColumn.HeaderText = "EyeColor";
            eyeColorDataGridViewTextBoxColumn.MinimumWidth = 6;
            eyeColorDataGridViewTextBoxColumn.Name = "eyeColorDataGridViewTextBoxColumn";
            eyeColorDataGridViewTextBoxColumn.Width = 125;
            // 
            // specialInfoDataGridViewTextBoxColumn
            // 
            specialInfoDataGridViewTextBoxColumn.DataPropertyName = "SpecialInfo";
            specialInfoDataGridViewTextBoxColumn.HeaderText = "SpecialInfo";
            specialInfoDataGridViewTextBoxColumn.MinimumWidth = 6;
            specialInfoDataGridViewTextBoxColumn.Name = "specialInfoDataGridViewTextBoxColumn";
            specialInfoDataGridViewTextBoxColumn.Width = 125;
            // 
            // citizenshipDataGridViewTextBoxColumn
            // 
            citizenshipDataGridViewTextBoxColumn.DataPropertyName = "Citizenship";
            citizenshipDataGridViewTextBoxColumn.HeaderText = "Citizenship";
            citizenshipDataGridViewTextBoxColumn.MinimumWidth = 6;
            citizenshipDataGridViewTextBoxColumn.Name = "citizenshipDataGridViewTextBoxColumn";
            citizenshipDataGridViewTextBoxColumn.Width = 125;
            // 
            // birthDateDataGridViewTextBoxColumn
            // 
            birthDateDataGridViewTextBoxColumn.DataPropertyName = "BirthDate";
            birthDateDataGridViewTextBoxColumn.HeaderText = "BirthDate";
            birthDateDataGridViewTextBoxColumn.MinimumWidth = 6;
            birthDateDataGridViewTextBoxColumn.Name = "birthDateDataGridViewTextBoxColumn";
            birthDateDataGridViewTextBoxColumn.Width = 125;
            // 
            // birthPlaceDataGridViewTextBoxColumn
            // 
            birthPlaceDataGridViewTextBoxColumn.DataPropertyName = "BirthPlace";
            birthPlaceDataGridViewTextBoxColumn.HeaderText = "BirthPlace";
            birthPlaceDataGridViewTextBoxColumn.MinimumWidth = 6;
            birthPlaceDataGridViewTextBoxColumn.Name = "birthPlaceDataGridViewTextBoxColumn";
            birthPlaceDataGridViewTextBoxColumn.Width = 125;
            // 
            // lastLocationDataGridViewTextBoxColumn
            // 
            lastLocationDataGridViewTextBoxColumn.DataPropertyName = "LastLocation";
            lastLocationDataGridViewTextBoxColumn.HeaderText = "LastLocation";
            lastLocationDataGridViewTextBoxColumn.MinimumWidth = 6;
            lastLocationDataGridViewTextBoxColumn.Name = "lastLocationDataGridViewTextBoxColumn";
            lastLocationDataGridViewTextBoxColumn.Width = 125;
            // 
            // languagesDataGridViewTextBoxColumn
            // 
            languagesDataGridViewTextBoxColumn.DataPropertyName = "Languages";
            languagesDataGridViewTextBoxColumn.HeaderText = "Languages";
            languagesDataGridViewTextBoxColumn.MinimumWidth = 6;
            languagesDataGridViewTextBoxColumn.Name = "languagesDataGridViewTextBoxColumn";
            languagesDataGridViewTextBoxColumn.Width = 125;
            // 
            // criminalProfessionDataGridViewTextBoxColumn
            // 
            criminalProfessionDataGridViewTextBoxColumn.DataPropertyName = "CriminalProfession";
            criminalProfessionDataGridViewTextBoxColumn.HeaderText = "CriminalProfession";
            criminalProfessionDataGridViewTextBoxColumn.MinimumWidth = 6;
            criminalProfessionDataGridViewTextBoxColumn.Name = "criminalProfessionDataGridViewTextBoxColumn";
            criminalProfessionDataGridViewTextBoxColumn.Width = 125;
            // 
            // isDeadDataGridViewCheckBoxColumn
            // 
            isDeadDataGridViewCheckBoxColumn.DataPropertyName = "IsDead";
            isDeadDataGridViewCheckBoxColumn.HeaderText = "IsDead";
            isDeadDataGridViewCheckBoxColumn.MinimumWidth = 6;
            isDeadDataGridViewCheckBoxColumn.Name = "isDeadDataGridViewCheckBoxColumn";
            isDeadDataGridViewCheckBoxColumn.Width = 125;
            // 
            // isArchiveDataGridViewCheckBoxColumn
            // 
            isArchiveDataGridViewCheckBoxColumn.DataPropertyName = "IsArchive";
            isArchiveDataGridViewCheckBoxColumn.HeaderText = "IsArchive";
            isArchiveDataGridViewCheckBoxColumn.MinimumWidth = 6;
            isArchiveDataGridViewCheckBoxColumn.Name = "isArchiveDataGridViewCheckBoxColumn";
            isArchiveDataGridViewCheckBoxColumn.Width = 125;
            // 
            // wantedDataGridViewCheckBoxColumn
            // 
            wantedDataGridViewCheckBoxColumn.DataPropertyName = "Wanted";
            wantedDataGridViewCheckBoxColumn.HeaderText = "Wanted";
            wantedDataGridViewCheckBoxColumn.MinimumWidth = 6;
            wantedDataGridViewCheckBoxColumn.Name = "wantedDataGridViewCheckBoxColumn";
            wantedDataGridViewCheckBoxColumn.Width = 125;
            // 
            // photoUrlDataGridViewTextBoxColumn
            // 
            photoUrlDataGridViewTextBoxColumn.DataPropertyName = "PhotoUrl";
            photoUrlDataGridViewTextBoxColumn.HeaderText = "PhotoUrl";
            photoUrlDataGridViewTextBoxColumn.MinimumWidth = 6;
            photoUrlDataGridViewTextBoxColumn.Name = "photoUrlDataGridViewTextBoxColumn";
            photoUrlDataGridViewTextBoxColumn.Resizable = DataGridViewTriState.True;
            photoUrlDataGridViewTextBoxColumn.Width = 125;
            // 
            // CriminalPersonManagement
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.White;
            ClientSize = new Size(1474, 687);
            Controls.Add(showImageBtn);
            Controls.Add(label1);
            Controls.Add(filterBox);
            Controls.Add(DeleteBtn);
            Controls.Add(AddBtn);
            Controls.Add(TitleLabel);
            Controls.Add(CrimesDataGrid);
            DoubleBuffered = true;
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            Name = "CriminalPersonManagement";
            ShowIcon = false;
            StartPosition = FormStartPosition.CenterScreen;
            Text = "CriminalPerson Management";
            Load += CriminalPersonManagement_Load;
            ((System.ComponentModel.ISupportInitialize)CrimesDataGrid).EndInit();
            ((System.ComponentModel.ISupportInitialize)personCriminalBindingSource4).EndInit();
            ((System.ComponentModel.ISupportInitialize)personCriminalBindingSource2).EndInit();
            ((System.ComponentModel.ISupportInitialize)personCriminalBindingSource).EndInit();
            ((System.ComponentModel.ISupportInitialize)personCriminalBindingSource1).EndInit();
            ((System.ComponentModel.ISupportInitialize)personCriminalBindingSource3).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private DataGridView CrimesDataGrid;
        private Label TitleLabel;
        private Button AddBtn;
        private Button DeleteBtn;
        private ComboBox filterBox;
        private Label label1;
        private BindingSource personCriminalBindingSource;
        private BindingSource personCriminalBindingSource1;
        private BindingSource personCriminalBindingSource2;
        private BindingSource personCriminalBindingSource4;
        private BindingSource personCriminalBindingSource3;
        private Button showImageBtn;
        private DataGridViewTextBoxColumn idCriminalDataGridViewTextBoxColumn;
        private DataGridViewTextBoxColumn firstNameDataGridViewTextBoxColumn;
        private DataGridViewTextBoxColumn lastNameDataGridViewTextBoxColumn;
        private DataGridViewTextBoxColumn nickNameDataGridViewTextBoxColumn;
        private DataGridViewTextBoxColumn heightDataGridViewTextBoxColumn;
        private DataGridViewTextBoxColumn hairColorDataGridViewTextBoxColumn;
        private DataGridViewTextBoxColumn eyeColorDataGridViewTextBoxColumn;
        private DataGridViewTextBoxColumn specialInfoDataGridViewTextBoxColumn;
        private DataGridViewTextBoxColumn citizenshipDataGridViewTextBoxColumn;
        private DataGridViewTextBoxColumn birthDateDataGridViewTextBoxColumn;
        private DataGridViewTextBoxColumn birthPlaceDataGridViewTextBoxColumn;
        private DataGridViewTextBoxColumn lastLocationDataGridViewTextBoxColumn;
        private DataGridViewTextBoxColumn languagesDataGridViewTextBoxColumn;
        private DataGridViewTextBoxColumn criminalProfessionDataGridViewTextBoxColumn;
        private DataGridViewCheckBoxColumn isDeadDataGridViewCheckBoxColumn;
        private DataGridViewCheckBoxColumn isArchiveDataGridViewCheckBoxColumn;
        private DataGridViewCheckBoxColumn wantedDataGridViewCheckBoxColumn;
        private DataGridViewTextBoxColumn photoUrlDataGridViewTextBoxColumn;
    }
}