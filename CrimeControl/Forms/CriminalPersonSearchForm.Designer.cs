namespace CrimeControl.Forms
{
    partial class CriminalPersonSearchForm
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
            returnSelectedBtn = new Button();
            groupBox2 = new GroupBox();
            FoundPersonTable = new DataGridView();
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
            personCriminalBindingSource = new BindingSource(components);
            groupBox3 = new GroupBox();
            nameSearchText = new TextBox();
            enableNameSearch = new CheckBox();
            groupBox4 = new GroupBox();
            lnameSearchText = new TextBox();
            enableLNameSearch = new CheckBox();
            groupBox5 = new GroupBox();
            birthPlaceSearchText = new TextBox();
            enableBirthPlaceSearch = new CheckBox();
            groupBox6 = new GroupBox();
            enableWantedSearch = new CheckBox();
            wantedSelectSearch = new ComboBox();
            groupBox7 = new GroupBox();
            enableCrimeParticipantSearch = new CheckBox();
            crimeParticipantSelectSearch = new ComboBox();
            groupBox8 = new GroupBox();
            birthDateSearchPicker = new DateTimePicker();
            enableBirthDateSearch = new CheckBox();
            searchBtn = new Button();
            returnFoundBtn = new Button();
            groupBox2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)FoundPersonTable).BeginInit();
            ((System.ComponentModel.ISupportInitialize)personCriminalBindingSource).BeginInit();
            groupBox3.SuspendLayout();
            groupBox4.SuspendLayout();
            groupBox5.SuspendLayout();
            groupBox6.SuspendLayout();
            groupBox7.SuspendLayout();
            groupBox8.SuspendLayout();
            SuspendLayout();
            // 
            // returnSelectedBtn
            // 
            returnSelectedBtn.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            returnSelectedBtn.Font = new Font("Segoe UI", 10F, FontStyle.Regular, GraphicsUnit.Point);
            returnSelectedBtn.Location = new Point(1275, 5);
            returnSelectedBtn.Name = "returnSelectedBtn";
            returnSelectedBtn.Size = new Size(187, 30);
            returnSelectedBtn.TabIndex = 2;
            returnSelectedBtn.Text = "Return Selected";
            returnSelectedBtn.UseVisualStyleBackColor = true;
            returnSelectedBtn.Click += returnSelectedBtn_Click;
            // 
            // groupBox2
            // 
            groupBox2.Controls.Add(FoundPersonTable);
            groupBox2.Font = new Font("Segoe UI Semibold", 10.8F, FontStyle.Bold, GraphicsUnit.Point);
            groupBox2.Location = new Point(12, 141);
            groupBox2.Name = "groupBox2";
            groupBox2.Size = new Size(1450, 534);
            groupBox2.TabIndex = 13;
            groupBox2.TabStop = false;
            groupBox2.Text = "Found";
            // 
            // FoundPersonTable
            // 
            FoundPersonTable.AllowUserToAddRows = false;
            FoundPersonTable.AllowUserToDeleteRows = false;
            FoundPersonTable.AllowUserToResizeRows = false;
            FoundPersonTable.AutoGenerateColumns = false;
            FoundPersonTable.BackgroundColor = SystemColors.InactiveCaption;
            FoundPersonTable.BorderStyle = BorderStyle.None;
            FoundPersonTable.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
            dataGridViewCellStyle1.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle1.BackColor = SystemColors.MenuText;
            dataGridViewCellStyle1.Font = new Font("Segoe UI Semibold", 10.8F, FontStyle.Bold, GraphicsUnit.Point);
            dataGridViewCellStyle1.ForeColor = Color.FromArgb(224, 224, 224);
            dataGridViewCellStyle1.SelectionBackColor = SystemColors.Highlight;
            dataGridViewCellStyle1.SelectionForeColor = SystemColors.HighlightText;
            dataGridViewCellStyle1.WrapMode = DataGridViewTriState.True;
            FoundPersonTable.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle1;
            FoundPersonTable.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            FoundPersonTable.Columns.AddRange(new DataGridViewColumn[] { idCriminalDataGridViewTextBoxColumn, firstNameDataGridViewTextBoxColumn, lastNameDataGridViewTextBoxColumn, nickNameDataGridViewTextBoxColumn, heightDataGridViewTextBoxColumn, hairColorDataGridViewTextBoxColumn, eyeColorDataGridViewTextBoxColumn, specialInfoDataGridViewTextBoxColumn, citizenshipDataGridViewTextBoxColumn, birthDateDataGridViewTextBoxColumn, birthPlaceDataGridViewTextBoxColumn, lastLocationDataGridViewTextBoxColumn, languagesDataGridViewTextBoxColumn, criminalProfessionDataGridViewTextBoxColumn, isDeadDataGridViewCheckBoxColumn, isArchiveDataGridViewCheckBoxColumn, wantedDataGridViewCheckBoxColumn, photoUrlDataGridViewTextBoxColumn });
            FoundPersonTable.DataSource = personCriminalBindingSource;
            FoundPersonTable.Dock = DockStyle.Fill;
            FoundPersonTable.Location = new Point(3, 27);
            FoundPersonTable.MultiSelect = false;
            FoundPersonTable.Name = "FoundPersonTable";
            FoundPersonTable.ReadOnly = true;
            FoundPersonTable.RowHeadersWidth = 51;
            FoundPersonTable.Size = new Size(1444, 504);
            FoundPersonTable.TabIndex = 7;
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
            firstNameDataGridViewTextBoxColumn.ReadOnly = true;
            firstNameDataGridViewTextBoxColumn.Width = 125;
            // 
            // lastNameDataGridViewTextBoxColumn
            // 
            lastNameDataGridViewTextBoxColumn.DataPropertyName = "LastName";
            lastNameDataGridViewTextBoxColumn.HeaderText = "LastName";
            lastNameDataGridViewTextBoxColumn.MinimumWidth = 6;
            lastNameDataGridViewTextBoxColumn.Name = "lastNameDataGridViewTextBoxColumn";
            lastNameDataGridViewTextBoxColumn.ReadOnly = true;
            lastNameDataGridViewTextBoxColumn.Width = 125;
            // 
            // nickNameDataGridViewTextBoxColumn
            // 
            nickNameDataGridViewTextBoxColumn.DataPropertyName = "NickName";
            nickNameDataGridViewTextBoxColumn.HeaderText = "NickName";
            nickNameDataGridViewTextBoxColumn.MinimumWidth = 6;
            nickNameDataGridViewTextBoxColumn.Name = "nickNameDataGridViewTextBoxColumn";
            nickNameDataGridViewTextBoxColumn.ReadOnly = true;
            nickNameDataGridViewTextBoxColumn.Width = 125;
            // 
            // heightDataGridViewTextBoxColumn
            // 
            heightDataGridViewTextBoxColumn.DataPropertyName = "Height";
            heightDataGridViewTextBoxColumn.HeaderText = "Height";
            heightDataGridViewTextBoxColumn.MinimumWidth = 6;
            heightDataGridViewTextBoxColumn.Name = "heightDataGridViewTextBoxColumn";
            heightDataGridViewTextBoxColumn.ReadOnly = true;
            heightDataGridViewTextBoxColumn.Width = 125;
            // 
            // hairColorDataGridViewTextBoxColumn
            // 
            hairColorDataGridViewTextBoxColumn.DataPropertyName = "HairColor";
            hairColorDataGridViewTextBoxColumn.HeaderText = "HairColor";
            hairColorDataGridViewTextBoxColumn.MinimumWidth = 6;
            hairColorDataGridViewTextBoxColumn.Name = "hairColorDataGridViewTextBoxColumn";
            hairColorDataGridViewTextBoxColumn.ReadOnly = true;
            hairColorDataGridViewTextBoxColumn.Width = 125;
            // 
            // eyeColorDataGridViewTextBoxColumn
            // 
            eyeColorDataGridViewTextBoxColumn.DataPropertyName = "EyeColor";
            eyeColorDataGridViewTextBoxColumn.HeaderText = "EyeColor";
            eyeColorDataGridViewTextBoxColumn.MinimumWidth = 6;
            eyeColorDataGridViewTextBoxColumn.Name = "eyeColorDataGridViewTextBoxColumn";
            eyeColorDataGridViewTextBoxColumn.ReadOnly = true;
            eyeColorDataGridViewTextBoxColumn.Width = 125;
            // 
            // specialInfoDataGridViewTextBoxColumn
            // 
            specialInfoDataGridViewTextBoxColumn.DataPropertyName = "SpecialInfo";
            specialInfoDataGridViewTextBoxColumn.HeaderText = "SpecialInfo";
            specialInfoDataGridViewTextBoxColumn.MinimumWidth = 6;
            specialInfoDataGridViewTextBoxColumn.Name = "specialInfoDataGridViewTextBoxColumn";
            specialInfoDataGridViewTextBoxColumn.ReadOnly = true;
            specialInfoDataGridViewTextBoxColumn.Width = 125;
            // 
            // citizenshipDataGridViewTextBoxColumn
            // 
            citizenshipDataGridViewTextBoxColumn.DataPropertyName = "Citizenship";
            citizenshipDataGridViewTextBoxColumn.HeaderText = "Citizenship";
            citizenshipDataGridViewTextBoxColumn.MinimumWidth = 6;
            citizenshipDataGridViewTextBoxColumn.Name = "citizenshipDataGridViewTextBoxColumn";
            citizenshipDataGridViewTextBoxColumn.ReadOnly = true;
            citizenshipDataGridViewTextBoxColumn.Width = 125;
            // 
            // birthDateDataGridViewTextBoxColumn
            // 
            birthDateDataGridViewTextBoxColumn.DataPropertyName = "BirthDate";
            birthDateDataGridViewTextBoxColumn.HeaderText = "BirthDate";
            birthDateDataGridViewTextBoxColumn.MinimumWidth = 6;
            birthDateDataGridViewTextBoxColumn.Name = "birthDateDataGridViewTextBoxColumn";
            birthDateDataGridViewTextBoxColumn.ReadOnly = true;
            birthDateDataGridViewTextBoxColumn.Width = 125;
            // 
            // birthPlaceDataGridViewTextBoxColumn
            // 
            birthPlaceDataGridViewTextBoxColumn.DataPropertyName = "BirthPlace";
            birthPlaceDataGridViewTextBoxColumn.HeaderText = "BirthPlace";
            birthPlaceDataGridViewTextBoxColumn.MinimumWidth = 6;
            birthPlaceDataGridViewTextBoxColumn.Name = "birthPlaceDataGridViewTextBoxColumn";
            birthPlaceDataGridViewTextBoxColumn.ReadOnly = true;
            birthPlaceDataGridViewTextBoxColumn.Width = 125;
            // 
            // lastLocationDataGridViewTextBoxColumn
            // 
            lastLocationDataGridViewTextBoxColumn.DataPropertyName = "LastLocation";
            lastLocationDataGridViewTextBoxColumn.HeaderText = "LastLocation";
            lastLocationDataGridViewTextBoxColumn.MinimumWidth = 6;
            lastLocationDataGridViewTextBoxColumn.Name = "lastLocationDataGridViewTextBoxColumn";
            lastLocationDataGridViewTextBoxColumn.ReadOnly = true;
            lastLocationDataGridViewTextBoxColumn.Width = 125;
            // 
            // languagesDataGridViewTextBoxColumn
            // 
            languagesDataGridViewTextBoxColumn.DataPropertyName = "Languages";
            languagesDataGridViewTextBoxColumn.HeaderText = "Languages";
            languagesDataGridViewTextBoxColumn.MinimumWidth = 6;
            languagesDataGridViewTextBoxColumn.Name = "languagesDataGridViewTextBoxColumn";
            languagesDataGridViewTextBoxColumn.ReadOnly = true;
            languagesDataGridViewTextBoxColumn.Width = 125;
            // 
            // criminalProfessionDataGridViewTextBoxColumn
            // 
            criminalProfessionDataGridViewTextBoxColumn.DataPropertyName = "CriminalProfession";
            criminalProfessionDataGridViewTextBoxColumn.HeaderText = "CriminalProfession";
            criminalProfessionDataGridViewTextBoxColumn.MinimumWidth = 6;
            criminalProfessionDataGridViewTextBoxColumn.Name = "criminalProfessionDataGridViewTextBoxColumn";
            criminalProfessionDataGridViewTextBoxColumn.ReadOnly = true;
            criminalProfessionDataGridViewTextBoxColumn.Width = 125;
            // 
            // isDeadDataGridViewCheckBoxColumn
            // 
            isDeadDataGridViewCheckBoxColumn.DataPropertyName = "IsDead";
            isDeadDataGridViewCheckBoxColumn.HeaderText = "IsDead";
            isDeadDataGridViewCheckBoxColumn.MinimumWidth = 6;
            isDeadDataGridViewCheckBoxColumn.Name = "isDeadDataGridViewCheckBoxColumn";
            isDeadDataGridViewCheckBoxColumn.ReadOnly = true;
            isDeadDataGridViewCheckBoxColumn.Width = 125;
            // 
            // isArchiveDataGridViewCheckBoxColumn
            // 
            isArchiveDataGridViewCheckBoxColumn.DataPropertyName = "IsArchive";
            isArchiveDataGridViewCheckBoxColumn.HeaderText = "IsArchive";
            isArchiveDataGridViewCheckBoxColumn.MinimumWidth = 6;
            isArchiveDataGridViewCheckBoxColumn.Name = "isArchiveDataGridViewCheckBoxColumn";
            isArchiveDataGridViewCheckBoxColumn.ReadOnly = true;
            isArchiveDataGridViewCheckBoxColumn.Width = 125;
            // 
            // wantedDataGridViewCheckBoxColumn
            // 
            wantedDataGridViewCheckBoxColumn.DataPropertyName = "Wanted";
            wantedDataGridViewCheckBoxColumn.HeaderText = "Wanted";
            wantedDataGridViewCheckBoxColumn.MinimumWidth = 6;
            wantedDataGridViewCheckBoxColumn.Name = "wantedDataGridViewCheckBoxColumn";
            wantedDataGridViewCheckBoxColumn.ReadOnly = true;
            wantedDataGridViewCheckBoxColumn.Width = 125;
            // 
            // photoUrlDataGridViewTextBoxColumn
            // 
            photoUrlDataGridViewTextBoxColumn.DataPropertyName = "PhotoUrl";
            photoUrlDataGridViewTextBoxColumn.HeaderText = "PhotoUrl";
            photoUrlDataGridViewTextBoxColumn.MinimumWidth = 6;
            photoUrlDataGridViewTextBoxColumn.Name = "photoUrlDataGridViewTextBoxColumn";
            photoUrlDataGridViewTextBoxColumn.ReadOnly = true;
            photoUrlDataGridViewTextBoxColumn.Width = 125;
            // 
            // personCriminalBindingSource
            // 
            personCriminalBindingSource.DataSource = typeof(Models.PersonCriminal);
            // 
            // groupBox3
            // 
            groupBox3.Controls.Add(nameSearchText);
            groupBox3.Controls.Add(enableNameSearch);
            groupBox3.Font = new Font("Segoe UI Semibold", 10.8F, FontStyle.Bold, GraphicsUnit.Point);
            groupBox3.Location = new Point(12, 5);
            groupBox3.Name = "groupBox3";
            groupBox3.Size = new Size(273, 65);
            groupBox3.TabIndex = 16;
            groupBox3.TabStop = false;
            groupBox3.Text = "First Name";
            // 
            // nameSearchText
            // 
            nameSearchText.Location = new Point(46, 26);
            nameSearchText.Name = "nameSearchText";
            nameSearchText.Size = new Size(221, 31);
            nameSearchText.TabIndex = 16;
            // 
            // enableNameSearch
            // 
            enableNameSearch.AutoSize = true;
            enableNameSearch.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point);
            enableNameSearch.Location = new Point(12, 33);
            enableNameSearch.Name = "enableNameSearch";
            enableNameSearch.Size = new Size(18, 17);
            enableNameSearch.TabIndex = 15;
            enableNameSearch.UseVisualStyleBackColor = true;
            enableNameSearch.CheckedChanged += UpdateButtons;
            // 
            // groupBox4
            // 
            groupBox4.Controls.Add(lnameSearchText);
            groupBox4.Controls.Add(enableLNameSearch);
            groupBox4.Font = new Font("Segoe UI Semibold", 10.8F, FontStyle.Bold, GraphicsUnit.Point);
            groupBox4.Location = new Point(291, 5);
            groupBox4.Name = "groupBox4";
            groupBox4.Size = new Size(273, 65);
            groupBox4.TabIndex = 17;
            groupBox4.TabStop = false;
            groupBox4.Text = "LastName";
            // 
            // lnameSearchText
            // 
            lnameSearchText.Location = new Point(46, 26);
            lnameSearchText.Name = "lnameSearchText";
            lnameSearchText.Size = new Size(221, 31);
            lnameSearchText.TabIndex = 16;
            // 
            // enableLNameSearch
            // 
            enableLNameSearch.AutoSize = true;
            enableLNameSearch.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point);
            enableLNameSearch.Location = new Point(12, 33);
            enableLNameSearch.Name = "enableLNameSearch";
            enableLNameSearch.Size = new Size(18, 17);
            enableLNameSearch.TabIndex = 15;
            enableLNameSearch.UseVisualStyleBackColor = true;
            enableLNameSearch.CheckedChanged += UpdateButtons;
            // 
            // groupBox5
            // 
            groupBox5.Controls.Add(birthPlaceSearchText);
            groupBox5.Controls.Add(enableBirthPlaceSearch);
            groupBox5.Font = new Font("Segoe UI Semibold", 10.8F, FontStyle.Bold, GraphicsUnit.Point);
            groupBox5.Location = new Point(570, 5);
            groupBox5.Name = "groupBox5";
            groupBox5.Size = new Size(273, 65);
            groupBox5.TabIndex = 18;
            groupBox5.TabStop = false;
            groupBox5.Text = "BirthPlace";
            // 
            // birthPlaceSearchText
            // 
            birthPlaceSearchText.Location = new Point(46, 26);
            birthPlaceSearchText.Name = "birthPlaceSearchText";
            birthPlaceSearchText.Size = new Size(221, 31);
            birthPlaceSearchText.TabIndex = 16;
            // 
            // enableBirthPlaceSearch
            // 
            enableBirthPlaceSearch.AutoSize = true;
            enableBirthPlaceSearch.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point);
            enableBirthPlaceSearch.Location = new Point(12, 33);
            enableBirthPlaceSearch.Name = "enableBirthPlaceSearch";
            enableBirthPlaceSearch.Size = new Size(18, 17);
            enableBirthPlaceSearch.TabIndex = 15;
            enableBirthPlaceSearch.UseVisualStyleBackColor = true;
            enableBirthPlaceSearch.CheckedChanged += UpdateButtons;
            // 
            // groupBox6
            // 
            groupBox6.Controls.Add(enableWantedSearch);
            groupBox6.Controls.Add(wantedSelectSearch);
            groupBox6.Font = new Font("Segoe UI Semibold", 10.8F, FontStyle.Bold, GraphicsUnit.Point);
            groupBox6.Location = new Point(291, 70);
            groupBox6.Name = "groupBox6";
            groupBox6.Size = new Size(273, 65);
            groupBox6.TabIndex = 19;
            groupBox6.TabStop = false;
            groupBox6.Text = "Wanted";
            // 
            // enableWantedSearch
            // 
            enableWantedSearch.AutoSize = true;
            enableWantedSearch.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point);
            enableWantedSearch.Location = new Point(12, 33);
            enableWantedSearch.Name = "enableWantedSearch";
            enableWantedSearch.Size = new Size(18, 17);
            enableWantedSearch.TabIndex = 15;
            enableWantedSearch.UseVisualStyleBackColor = true;
            enableWantedSearch.CheckedChanged += UpdateButtons;
            // 
            // wantedSelectSearch
            // 
            wantedSelectSearch.DropDownStyle = ComboBoxStyle.DropDownList;
            wantedSelectSearch.FormattingEnabled = true;
            wantedSelectSearch.Items.AddRange(new object[] { "Not Wanted", "Wanted" });
            wantedSelectSearch.Location = new Point(46, 26);
            wantedSelectSearch.Name = "wantedSelectSearch";
            wantedSelectSearch.Size = new Size(221, 33);
            wantedSelectSearch.TabIndex = 9;
            // 
            // groupBox7
            // 
            groupBox7.Controls.Add(enableCrimeParticipantSearch);
            groupBox7.Controls.Add(crimeParticipantSelectSearch);
            groupBox7.Font = new Font("Segoe UI Semibold", 10.8F, FontStyle.Bold, GraphicsUnit.Point);
            groupBox7.Location = new Point(12, 68);
            groupBox7.Name = "groupBox7";
            groupBox7.Size = new Size(273, 65);
            groupBox7.TabIndex = 20;
            groupBox7.TabStop = false;
            groupBox7.Text = "CrimeParticipant";
            // 
            // enableCrimeParticipantSearch
            // 
            enableCrimeParticipantSearch.AutoSize = true;
            enableCrimeParticipantSearch.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point);
            enableCrimeParticipantSearch.Location = new Point(12, 33);
            enableCrimeParticipantSearch.Name = "enableCrimeParticipantSearch";
            enableCrimeParticipantSearch.Size = new Size(18, 17);
            enableCrimeParticipantSearch.TabIndex = 15;
            enableCrimeParticipantSearch.UseVisualStyleBackColor = true;
            enableCrimeParticipantSearch.CheckedChanged += UpdateButtons;
            // 
            // crimeParticipantSelectSearch
            // 
            crimeParticipantSelectSearch.DropDownStyle = ComboBoxStyle.DropDownList;
            crimeParticipantSelectSearch.FormattingEnabled = true;
            crimeParticipantSelectSearch.Items.AddRange(new object[] { "Not Have Crime", "Have Crime" });
            crimeParticipantSelectSearch.Location = new Point(46, 26);
            crimeParticipantSelectSearch.Name = "crimeParticipantSelectSearch";
            crimeParticipantSelectSearch.Size = new Size(221, 33);
            crimeParticipantSelectSearch.TabIndex = 9;
            // 
            // groupBox8
            // 
            groupBox8.Controls.Add(birthDateSearchPicker);
            groupBox8.Controls.Add(enableBirthDateSearch);
            groupBox8.Font = new Font("Segoe UI Semibold", 10.8F, FontStyle.Bold, GraphicsUnit.Point);
            groupBox8.Location = new Point(570, 70);
            groupBox8.Name = "groupBox8";
            groupBox8.Size = new Size(273, 65);
            groupBox8.TabIndex = 21;
            groupBox8.TabStop = false;
            groupBox8.Text = "BirthDate";
            // 
            // birthDateSearchPicker
            // 
            birthDateSearchPicker.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            birthDateSearchPicker.Location = new Point(46, 25);
            birthDateSearchPicker.Name = "birthDateSearchPicker";
            birthDateSearchPicker.Size = new Size(221, 31);
            birthDateSearchPicker.TabIndex = 16;
            // 
            // enableBirthDateSearch
            // 
            enableBirthDateSearch.AutoSize = true;
            enableBirthDateSearch.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point);
            enableBirthDateSearch.Location = new Point(12, 33);
            enableBirthDateSearch.Name = "enableBirthDateSearch";
            enableBirthDateSearch.Size = new Size(18, 17);
            enableBirthDateSearch.TabIndex = 15;
            enableBirthDateSearch.UseVisualStyleBackColor = true;
            enableBirthDateSearch.CheckedChanged += UpdateButtons;
            // 
            // searchBtn
            // 
            searchBtn.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            searchBtn.Font = new Font("Segoe UI", 10F, FontStyle.Regular, GraphicsUnit.Point);
            searchBtn.Location = new Point(1275, 119);
            searchBtn.Name = "searchBtn";
            searchBtn.Size = new Size(187, 30);
            searchBtn.TabIndex = 22;
            searchBtn.Text = "Search";
            searchBtn.UseVisualStyleBackColor = true;
            searchBtn.Click += searchBtn_Click;
            // 
            // returnFoundBtn
            // 
            returnFoundBtn.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            returnFoundBtn.Font = new Font("Segoe UI", 10F, FontStyle.Regular, GraphicsUnit.Point);
            returnFoundBtn.Location = new Point(1275, 38);
            returnFoundBtn.Name = "returnFoundBtn";
            returnFoundBtn.Size = new Size(187, 30);
            returnFoundBtn.TabIndex = 23;
            returnFoundBtn.Text = "Return Found";
            returnFoundBtn.UseVisualStyleBackColor = true;
            returnFoundBtn.Click += returnFoundBtn_Click;
            // 
            // CriminalPersonSearchForm
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.White;
            ClientSize = new Size(1474, 687);
            Controls.Add(returnFoundBtn);
            Controls.Add(searchBtn);
            Controls.Add(groupBox8);
            Controls.Add(returnSelectedBtn);
            Controls.Add(groupBox7);
            Controls.Add(groupBox6);
            Controls.Add(groupBox5);
            Controls.Add(groupBox4);
            Controls.Add(groupBox3);
            Controls.Add(groupBox2);
            DoubleBuffered = true;
            FormBorderStyle = FormBorderStyle.FixedSingle;
            KeyPreview = true;
            MaximizeBox = false;
            Name = "CriminalPersonSearchForm";
            ShowIcon = false;
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Find Person Criminal";
            Load += CriminalPersonSearch_Load;
            KeyDown += CriminalPersonSearchForm_KeyDown;
            groupBox2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)FoundPersonTable).EndInit();
            ((System.ComponentModel.ISupportInitialize)personCriminalBindingSource).EndInit();
            groupBox3.ResumeLayout(false);
            groupBox3.PerformLayout();
            groupBox4.ResumeLayout(false);
            groupBox4.PerformLayout();
            groupBox5.ResumeLayout(false);
            groupBox5.PerformLayout();
            groupBox6.ResumeLayout(false);
            groupBox6.PerformLayout();
            groupBox7.ResumeLayout(false);
            groupBox7.PerformLayout();
            groupBox8.ResumeLayout(false);
            groupBox8.PerformLayout();
            ResumeLayout(false);
        }

        #endregion
        private Button returnSelectedBtn;
        private GroupBox groupBox2;
        private DataGridView FoundPersonTable;
        private GroupBox groupBox3;
        private CheckBox enableNameSearch;
        private TextBox nameSearchText;
        private GroupBox groupBox4;
        private TextBox lnameSearchText;
        private CheckBox enableLNameSearch;
        private GroupBox groupBox5;
        private TextBox birthPlaceSearchText;
        private CheckBox enableBirthPlaceSearch;
        private GroupBox groupBox6;
        private CheckBox enableWantedSearch;
        private ComboBox wantedSelectSearch;
        private GroupBox groupBox7;
        private CheckBox enableCrimeParticipantSearch;
        private ComboBox crimeParticipantSelectSearch;
        private GroupBox groupBox8;
        private CheckBox enableBirthDateSearch;
        private DateTimePicker birthDateSearchPicker;
        private Button searchBtn;
        private Button returnFoundBtn;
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
        private BindingSource personCriminalBindingSource;
    }
}