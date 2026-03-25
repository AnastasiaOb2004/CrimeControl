namespace CrimeControl.Forms
{
    partial class ManageCriminalGangsForm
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
            DataGridViewCellStyle dataGridViewCellStyle2 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle3 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle4 = new DataGridViewCellStyle();
            GangsGrid = new DataGridView();
            IdGang = new DataGridViewTextBoxColumn();
            NameGang = new DataGridViewTextBoxColumn();
            Territory = new DataGridViewTextBoxColumn();
            criminalGangBindingSource = new BindingSource(components);
            TitleLabel = new Label();
            AddBtn = new Button();
            DeleteBtn = new Button();
            membersPanel = new GroupBox();
            SelectedGangMemberPanel = new Panel();
            groupBox2 = new GroupBox();
            enteredToGangDate = new DateTimePicker();
            groupBox1 = new GroupBox();
            TitleInGangInput = new TextBox();
            deleteInGangMemberBtn = new Button();
            groupBox4 = new GroupBox();
            leavedDateSelector = new DateTimePicker();
            enableLeavedCheck = new CheckBox();
            addMembersBtn = new Button();
            GangMembersGrid = new DataGridView();
            idCriminalDataGridViewTextBoxColumn = new DataGridViewTextBoxColumn();
            fullNameDataGridViewTextBoxColumn = new DataGridViewTextBoxColumn();
            idGangDataGridViewTextBoxColumn = new DataGridViewTextBoxColumn();
            dateEnterDataGridViewTextBoxColumn = new DataGridViewTextBoxColumn();
            dateExitDataGridViewTextBoxColumn = new DataGridViewTextBoxColumn();
            personTitleDataGridViewTextBoxColumn = new DataGridViewTextBoxColumn();
            personGangMemberBindingSource = new BindingSource(components);
            ((System.ComponentModel.ISupportInitialize)GangsGrid).BeginInit();
            ((System.ComponentModel.ISupportInitialize)criminalGangBindingSource).BeginInit();
            membersPanel.SuspendLayout();
            SelectedGangMemberPanel.SuspendLayout();
            groupBox2.SuspendLayout();
            groupBox1.SuspendLayout();
            groupBox4.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)GangMembersGrid).BeginInit();
            ((System.ComponentModel.ISupportInitialize)personGangMemberBindingSource).BeginInit();
            SuspendLayout();
            // 
            // GangsGrid
            // 
            GangsGrid.AllowUserToAddRows = false;
            GangsGrid.AllowUserToDeleteRows = false;
            GangsGrid.AllowUserToResizeColumns = false;
            GangsGrid.AllowUserToResizeRows = false;
            GangsGrid.Anchor = AnchorStyles.Left | AnchorStyles.Right;
            GangsGrid.AutoGenerateColumns = false;
            GangsGrid.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.DisplayedCells;
            GangsGrid.BackgroundColor = SystemColors.InactiveCaption;
            GangsGrid.BorderStyle = BorderStyle.None;
            GangsGrid.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
            dataGridViewCellStyle1.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle1.BackColor = SystemColors.MenuText;
            dataGridViewCellStyle1.Font = new Font("Segoe UI", 9F, FontStyle.Regular, GraphicsUnit.Point);
            dataGridViewCellStyle1.ForeColor = Color.FromArgb(224, 224, 224);
            dataGridViewCellStyle1.SelectionBackColor = SystemColors.Highlight;
            dataGridViewCellStyle1.SelectionForeColor = SystemColors.HighlightText;
            dataGridViewCellStyle1.WrapMode = DataGridViewTriState.True;
            GangsGrid.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle1;
            GangsGrid.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            GangsGrid.Columns.AddRange(new DataGridViewColumn[] { IdGang, NameGang, Territory });
            GangsGrid.DataSource = criminalGangBindingSource;
            GangsGrid.EditMode = DataGridViewEditMode.EditOnEnter;
            GangsGrid.Location = new Point(6, 40);
            GangsGrid.MultiSelect = false;
            GangsGrid.Name = "GangsGrid";
            GangsGrid.RowHeadersWidth = 51;
            GangsGrid.Size = new Size(1095, 210);
            GangsGrid.TabIndex = 0;
            // 
            // IdGang
            // 
            IdGang.DataPropertyName = "IdGang";
            IdGang.HeaderText = "IdGang";
            IdGang.MinimumWidth = 6;
            IdGang.Name = "IdGang";
            IdGang.ReadOnly = true;
            IdGang.Width = 86;
            // 
            // NameGang
            // 
            NameGang.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
            NameGang.DataPropertyName = "NameGang";
            NameGang.HeaderText = "NameGang";
            NameGang.MinimumWidth = 6;
            NameGang.Name = "NameGang";
            // 
            // Territory
            // 
            Territory.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
            Territory.DataPropertyName = "Territory";
            Territory.HeaderText = "Territory";
            Territory.MinimumWidth = 6;
            Territory.Name = "Territory";
            // 
            // criminalGangBindingSource
            // 
            criminalGangBindingSource.DataSource = typeof(Models.CriminalGang);
            // 
            // TitleLabel
            // 
            TitleLabel.AutoSize = true;
            TitleLabel.Font = new Font("Microsoft Sans Serif", 16.2F, FontStyle.Bold, GraphicsUnit.Point);
            TitleLabel.Location = new Point(0, 5);
            TitleLabel.Margin = new Padding(0);
            TitleLabel.Name = "TitleLabel";
            TitleLabel.Size = new Size(103, 32);
            TitleLabel.TabIndex = 1;
            TitleLabel.Text = "Gangs";
            // 
            // AddBtn
            // 
            AddBtn.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            AddBtn.Font = new Font("Segoe UI", 10F, FontStyle.Regular, GraphicsUnit.Point);
            AddBtn.Location = new Point(906, 4);
            AddBtn.Name = "AddBtn";
            AddBtn.Size = new Size(187, 30);
            AddBtn.TabIndex = 2;
            AddBtn.Text = "Add Gang";
            AddBtn.UseVisualStyleBackColor = true;
            AddBtn.Click += AddBtn_Click;
            // 
            // DeleteBtn
            // 
            DeleteBtn.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            DeleteBtn.Font = new Font("Segoe UI", 10F, FontStyle.Regular, GraphicsUnit.Point);
            DeleteBtn.Location = new Point(713, 4);
            DeleteBtn.Name = "DeleteBtn";
            DeleteBtn.Size = new Size(187, 30);
            DeleteBtn.TabIndex = 3;
            DeleteBtn.Text = "Delete Gang";
            DeleteBtn.UseVisualStyleBackColor = true;
            DeleteBtn.Click += DeleteBtn_Click;
            // 
            // membersPanel
            // 
            membersPanel.Controls.Add(SelectedGangMemberPanel);
            membersPanel.Controls.Add(addMembersBtn);
            membersPanel.Controls.Add(GangMembersGrid);
            membersPanel.Font = new Font("Segoe UI Semibold", 10.8F, FontStyle.Bold, GraphicsUnit.Point);
            membersPanel.Location = new Point(0, 256);
            membersPanel.Name = "membersPanel";
            membersPanel.Size = new Size(1101, 295);
            membersPanel.TabIndex = 13;
            membersPanel.TabStop = false;
            membersPanel.Text = "Members";
            // 
            // SelectedGangMemberPanel
            // 
            SelectedGangMemberPanel.Controls.Add(groupBox2);
            SelectedGangMemberPanel.Controls.Add(groupBox1);
            SelectedGangMemberPanel.Controls.Add(deleteInGangMemberBtn);
            SelectedGangMemberPanel.Controls.Add(groupBox4);
            SelectedGangMemberPanel.Location = new Point(828, 50);
            SelectedGangMemberPanel.Name = "SelectedGangMemberPanel";
            SelectedGangMemberPanel.Size = new Size(273, 245);
            SelectedGangMemberPanel.TabIndex = 19;
            // 
            // groupBox2
            // 
            groupBox2.Controls.Add(enteredToGangDate);
            groupBox2.Font = new Font("Segoe UI Semibold", 10.8F, FontStyle.Bold, GraphicsUnit.Point);
            groupBox2.Location = new Point(3, 68);
            groupBox2.Name = "groupBox2";
            groupBox2.Size = new Size(267, 65);
            groupBox2.TabIndex = 19;
            groupBox2.TabStop = false;
            groupBox2.Text = "Entered to Gang";
            // 
            // enteredToGangDate
            // 
            enteredToGangDate.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            enteredToGangDate.Location = new Point(14, 24);
            enteredToGangDate.Name = "enteredToGangDate";
            enteredToGangDate.Size = new Size(245, 31);
            enteredToGangDate.TabIndex = 17;
            enteredToGangDate.ValueChanged += UpdateSelectedGangMember;
            // 
            // groupBox1
            // 
            groupBox1.Controls.Add(TitleInGangInput);
            groupBox1.Font = new Font("Segoe UI Semibold", 10.8F, FontStyle.Bold, GraphicsUnit.Point);
            groupBox1.Location = new Point(3, 3);
            groupBox1.Name = "groupBox1";
            groupBox1.Size = new Size(267, 65);
            groupBox1.TabIndex = 19;
            groupBox1.TabStop = false;
            groupBox1.Text = "Title In Gang";
            // 
            // TitleInGangInput
            // 
            TitleInGangInput.Location = new Point(14, 28);
            TitleInGangInput.Name = "TitleInGangInput";
            TitleInGangInput.Size = new Size(245, 31);
            TitleInGangInput.TabIndex = 17;
            TitleInGangInput.TextChanged += UpdateSelectedGangMember;
            TitleInGangInput.Validating += TitleInGangInput_Validating;
            // 
            // deleteInGangMemberBtn
            // 
            deleteInGangMemberBtn.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            deleteInGangMemberBtn.Font = new Font("Segoe UI", 10F, FontStyle.Regular, GraphicsUnit.Point);
            deleteInGangMemberBtn.Location = new Point(47, 206);
            deleteInGangMemberBtn.Name = "deleteInGangMemberBtn";
            deleteInGangMemberBtn.Size = new Size(187, 30);
            deleteInGangMemberBtn.TabIndex = 20;
            deleteInGangMemberBtn.Text = "Delete";
            deleteInGangMemberBtn.UseVisualStyleBackColor = true;
            deleteInGangMemberBtn.Click += deleteInGangMemberBtn_Click;
            // 
            // groupBox4
            // 
            groupBox4.Controls.Add(leavedDateSelector);
            groupBox4.Controls.Add(enableLeavedCheck);
            groupBox4.Font = new Font("Segoe UI Semibold", 10.8F, FontStyle.Bold, GraphicsUnit.Point);
            groupBox4.Location = new Point(3, 135);
            groupBox4.Name = "groupBox4";
            groupBox4.Size = new Size(267, 65);
            groupBox4.TabIndex = 18;
            groupBox4.TabStop = false;
            groupBox4.Text = "Leaved from gang";
            // 
            // leavedDateSelector
            // 
            leavedDateSelector.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            leavedDateSelector.Location = new Point(36, 24);
            leavedDateSelector.Name = "leavedDateSelector";
            leavedDateSelector.Size = new Size(223, 31);
            leavedDateSelector.TabIndex = 17;
            leavedDateSelector.ValueChanged += UpdateSelectedGangMember;
            // 
            // enableLeavedCheck
            // 
            enableLeavedCheck.AutoSize = true;
            enableLeavedCheck.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point);
            enableLeavedCheck.Location = new Point(12, 33);
            enableLeavedCheck.Name = "enableLeavedCheck";
            enableLeavedCheck.Size = new Size(18, 17);
            enableLeavedCheck.TabIndex = 15;
            enableLeavedCheck.UseVisualStyleBackColor = true;
            enableLeavedCheck.CheckedChanged += UpdateSelectedGangMember;
            // 
            // addMembersBtn
            // 
            addMembersBtn.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            addMembersBtn.Font = new Font("Segoe UI", 10F, FontStyle.Regular, GraphicsUnit.Point);
            addMembersBtn.Location = new Point(875, 14);
            addMembersBtn.Name = "addMembersBtn";
            addMembersBtn.Size = new Size(187, 30);
            addMembersBtn.TabIndex = 14;
            addMembersBtn.Text = "Add Members";
            addMembersBtn.UseVisualStyleBackColor = true;
            addMembersBtn.Click += addMembersBtn_Click;
            // 
            // GangMembersGrid
            // 
            GangMembersGrid.AllowUserToAddRows = false;
            GangMembersGrid.AllowUserToDeleteRows = false;
            GangMembersGrid.AllowUserToResizeColumns = false;
            GangMembersGrid.AllowUserToResizeRows = false;
            GangMembersGrid.AutoGenerateColumns = false;
            GangMembersGrid.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.DisplayedCells;
            GangMembersGrid.BackgroundColor = SystemColors.InactiveCaption;
            GangMembersGrid.BorderStyle = BorderStyle.None;
            GangMembersGrid.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
            dataGridViewCellStyle2.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle2.BackColor = SystemColors.MenuText;
            dataGridViewCellStyle2.Font = new Font("Segoe UI Semibold", 10.8F, FontStyle.Bold, GraphicsUnit.Point);
            dataGridViewCellStyle2.ForeColor = Color.FromArgb(224, 224, 224);
            dataGridViewCellStyle2.SelectionBackColor = SystemColors.Highlight;
            dataGridViewCellStyle2.SelectionForeColor = SystemColors.HighlightText;
            dataGridViewCellStyle2.WrapMode = DataGridViewTriState.True;
            GangMembersGrid.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle2;
            GangMembersGrid.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            GangMembersGrid.Columns.AddRange(new DataGridViewColumn[] { idCriminalDataGridViewTextBoxColumn, fullNameDataGridViewTextBoxColumn, idGangDataGridViewTextBoxColumn, dateEnterDataGridViewTextBoxColumn, dateExitDataGridViewTextBoxColumn, personTitleDataGridViewTextBoxColumn });
            GangMembersGrid.DataSource = personGangMemberBindingSource;
            GangMembersGrid.Location = new Point(12, 30);
            GangMembersGrid.MultiSelect = false;
            GangMembersGrid.Name = "GangMembersGrid";
            GangMembersGrid.ReadOnly = true;
            GangMembersGrid.RowHeadersWidth = 51;
            GangMembersGrid.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            GangMembersGrid.Size = new Size(810, 265);
            GangMembersGrid.TabIndex = 7;
            // 
            // idCriminalDataGridViewTextBoxColumn
            // 
            idCriminalDataGridViewTextBoxColumn.DataPropertyName = "IdCriminal";
            idCriminalDataGridViewTextBoxColumn.HeaderText = "IdCriminal";
            idCriminalDataGridViewTextBoxColumn.MinimumWidth = 6;
            idCriminalDataGridViewTextBoxColumn.Name = "idCriminalDataGridViewTextBoxColumn";
            idCriminalDataGridViewTextBoxColumn.ReadOnly = true;
            idCriminalDataGridViewTextBoxColumn.Width = 126;
            // 
            // fullNameDataGridViewTextBoxColumn
            // 
            fullNameDataGridViewTextBoxColumn.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
            fullNameDataGridViewTextBoxColumn.DataPropertyName = "FullName";
            fullNameDataGridViewTextBoxColumn.HeaderText = "FullName";
            fullNameDataGridViewTextBoxColumn.MinimumWidth = 6;
            fullNameDataGridViewTextBoxColumn.Name = "fullNameDataGridViewTextBoxColumn";
            fullNameDataGridViewTextBoxColumn.ReadOnly = true;
            // 
            // idGangDataGridViewTextBoxColumn
            // 
            idGangDataGridViewTextBoxColumn.DataPropertyName = "IdGang";
            idGangDataGridViewTextBoxColumn.HeaderText = "IdGang";
            idGangDataGridViewTextBoxColumn.MinimumWidth = 6;
            idGangDataGridViewTextBoxColumn.Name = "idGangDataGridViewTextBoxColumn";
            idGangDataGridViewTextBoxColumn.ReadOnly = true;
            idGangDataGridViewTextBoxColumn.Visible = false;
            idGangDataGridViewTextBoxColumn.Width = 101;
            // 
            // dateEnterDataGridViewTextBoxColumn
            // 
            dateEnterDataGridViewTextBoxColumn.DataPropertyName = "DateEnter";
            dataGridViewCellStyle3.Format = "d";
            dateEnterDataGridViewTextBoxColumn.DefaultCellStyle = dataGridViewCellStyle3;
            dateEnterDataGridViewTextBoxColumn.HeaderText = "DateEnter";
            dateEnterDataGridViewTextBoxColumn.MinimumWidth = 6;
            dateEnterDataGridViewTextBoxColumn.Name = "dateEnterDataGridViewTextBoxColumn";
            dateEnterDataGridViewTextBoxColumn.ReadOnly = true;
            dateEnterDataGridViewTextBoxColumn.Width = 124;
            // 
            // dateExitDataGridViewTextBoxColumn
            // 
            dateExitDataGridViewTextBoxColumn.DataPropertyName = "DateExit";
            dataGridViewCellStyle4.Format = "d";
            dataGridViewCellStyle4.NullValue = "Still in gang";
            dateExitDataGridViewTextBoxColumn.DefaultCellStyle = dataGridViewCellStyle4;
            dateExitDataGridViewTextBoxColumn.HeaderText = "DateExit";
            dateExitDataGridViewTextBoxColumn.MinimumWidth = 6;
            dateExitDataGridViewTextBoxColumn.Name = "dateExitDataGridViewTextBoxColumn";
            dateExitDataGridViewTextBoxColumn.ReadOnly = true;
            dateExitDataGridViewTextBoxColumn.Width = 110;
            // 
            // personTitleDataGridViewTextBoxColumn
            // 
            personTitleDataGridViewTextBoxColumn.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
            personTitleDataGridViewTextBoxColumn.DataPropertyName = "PersonTitle";
            personTitleDataGridViewTextBoxColumn.HeaderText = "PersonTitle";
            personTitleDataGridViewTextBoxColumn.MinimumWidth = 6;
            personTitleDataGridViewTextBoxColumn.Name = "personTitleDataGridViewTextBoxColumn";
            personTitleDataGridViewTextBoxColumn.ReadOnly = true;
            // 
            // personGangMemberBindingSource
            // 
            personGangMemberBindingSource.DataSource = typeof(UiModels.PersonGangMember);
            // 
            // ManageCriminalGangsForm
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.White;
            ClientSize = new Size(1105, 554);
            Controls.Add(membersPanel);
            Controls.Add(DeleteBtn);
            Controls.Add(AddBtn);
            Controls.Add(TitleLabel);
            Controls.Add(GangsGrid);
            DoubleBuffered = true;
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            Name = "ManageCriminalGangsForm";
            ShowIcon = false;
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Manage Gangs";
            Load += ManageCrimesForm_Load;
            ((System.ComponentModel.ISupportInitialize)GangsGrid).EndInit();
            ((System.ComponentModel.ISupportInitialize)criminalGangBindingSource).EndInit();
            membersPanel.ResumeLayout(false);
            SelectedGangMemberPanel.ResumeLayout(false);
            groupBox2.ResumeLayout(false);
            groupBox1.ResumeLayout(false);
            groupBox1.PerformLayout();
            groupBox4.ResumeLayout(false);
            groupBox4.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)GangMembersGrid).EndInit();
            ((System.ComponentModel.ISupportInitialize)personGangMemberBindingSource).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private DataGridView GangsGrid;
        private Label TitleLabel;
        private Button AddBtn;
        private Button DeleteBtn;
        private GroupBox membersPanel;
        private DataGridView GangMembersGrid;
        private Button addMembersBtn;
        private GroupBox groupBox4;
        private CheckBox enableLeavedCheck;
        private DateTimePicker leavedDateSelector;
        private Panel SelectedGangMemberPanel;
        private GroupBox groupBox1;
        private Button deleteInGangMemberBtn;
        private TextBox TitleInGangInput;
        private GroupBox groupBox2;
        private DateTimePicker enteredToGangDate;
        private BindingSource criminalGangBindingSource;
        private DataGridViewTextBoxColumn IdGang;
        private DataGridViewTextBoxColumn NameGang;
        private DataGridViewTextBoxColumn Territory;
        private BindingSource personGangMemberBindingSource;
        private DataGridViewTextBoxColumn idCriminalDataGridViewTextBoxColumn;
        private DataGridViewTextBoxColumn fullNameDataGridViewTextBoxColumn;
        private DataGridViewTextBoxColumn idGangDataGridViewTextBoxColumn;
        private DataGridViewTextBoxColumn dateEnterDataGridViewTextBoxColumn;
        private DataGridViewTextBoxColumn dateExitDataGridViewTextBoxColumn;
        private DataGridViewTextBoxColumn personTitleDataGridViewTextBoxColumn;
    }
}