namespace CrimeControl.Forms
{
    partial class ManageCrimesForm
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
            TitleLabel = new Label();
            AddBtn = new Button();
            DeleteBtn = new Button();
            OpenCrimeCaseBtn = new Button();
            CrimesDataGrid = new DataGridView();
            IdCrime = new DataGridViewTextBoxColumn();
            CrimeDate = new DataGridViewTextBoxColumn();
            CrimeTitle = new DataGridViewTextBoxColumn();
            CrimeDescription = new DataGridViewTextBoxColumn();
            HasCriminalCase = new DataGridViewCheckBoxColumn();
            openStatusedCrimeBindingSource = new BindingSource(components);
            ((System.ComponentModel.ISupportInitialize)CrimesDataGrid).BeginInit();
            ((System.ComponentModel.ISupportInitialize)openStatusedCrimeBindingSource).BeginInit();
            SuspendLayout();
            // 
            // TitleLabel
            // 
            TitleLabel.AutoSize = true;
            TitleLabel.Font = new Font("Microsoft Sans Serif", 16.2F, FontStyle.Bold, GraphicsUnit.Point);
            TitleLabel.Location = new Point(0, 5);
            TitleLabel.Margin = new Padding(0);
            TitleLabel.Name = "TitleLabel";
            TitleLabel.Size = new Size(128, 32);
            TitleLabel.TabIndex = 1;
            TitleLabel.Text = "CRIMES";
            // 
            // AddBtn
            // 
            AddBtn.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            AddBtn.Font = new Font("Segoe UI", 10F, FontStyle.Regular, GraphicsUnit.Point);
            AddBtn.Location = new Point(806, 4);
            AddBtn.Name = "AddBtn";
            AddBtn.Size = new Size(187, 30);
            AddBtn.TabIndex = 2;
            AddBtn.Text = "Add Crime";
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
            DeleteBtn.Text = "Delete Crime";
            DeleteBtn.UseVisualStyleBackColor = true;
            DeleteBtn.Click += DeleteBtn_Click;
            // 
            // OpenCrimeCaseBtn
            // 
            OpenCrimeCaseBtn.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            OpenCrimeCaseBtn.Font = new Font("Segoe UI", 10F, FontStyle.Regular, GraphicsUnit.Point);
            OpenCrimeCaseBtn.Location = new Point(420, 5);
            OpenCrimeCaseBtn.Name = "OpenCrimeCaseBtn";
            OpenCrimeCaseBtn.Size = new Size(187, 30);
            OpenCrimeCaseBtn.TabIndex = 4;
            OpenCrimeCaseBtn.Text = "Open Criminal Case";
            OpenCrimeCaseBtn.UseVisualStyleBackColor = true;
            OpenCrimeCaseBtn.Click += OpenCrimeCaseBtn_Click;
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
            CrimesDataGrid.Columns.AddRange(new DataGridViewColumn[] { IdCrime, CrimeDate, CrimeTitle, CrimeDescription, HasCriminalCase });
            CrimesDataGrid.DataSource = openStatusedCrimeBindingSource;
            CrimesDataGrid.EditMode = DataGridViewEditMode.EditOnEnter;
            CrimesDataGrid.Location = new Point(0, 40);
            CrimesDataGrid.MultiSelect = false;
            CrimesDataGrid.Name = "CrimesDataGrid";
            CrimesDataGrid.RowHeadersWidth = 51;
            CrimesDataGrid.Size = new Size(1007, 423);
            CrimesDataGrid.TabIndex = 0;
            // 
            // IdCrime
            // 
            IdCrime.DataPropertyName = "IdCrime";
            IdCrime.HeaderText = "IdCrime";
            IdCrime.MinimumWidth = 6;
            IdCrime.Name = "IdCrime";
            IdCrime.ReadOnly = true;
            IdCrime.Resizable = DataGridViewTriState.False;
            IdCrime.Width = 125;
            // 
            // CrimeDate
            // 
            CrimeDate.DataPropertyName = "CrimeDate";
            CrimeDate.HeaderText = "CrimeDate";
            CrimeDate.MinimumWidth = 6;
            CrimeDate.Name = "CrimeDate";
            CrimeDate.Width = 125;
            // 
            // CrimeTitle
            // 
            CrimeTitle.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
            CrimeTitle.DataPropertyName = "CrimeTitle";
            CrimeTitle.HeaderText = "CrimeTitle";
            CrimeTitle.MinimumWidth = 6;
            CrimeTitle.Name = "CrimeTitle";
            // 
            // CrimeDescription
            // 
            CrimeDescription.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
            CrimeDescription.DataPropertyName = "CrimeDescription";
            CrimeDescription.HeaderText = "CrimeDescription";
            CrimeDescription.MinimumWidth = 6;
            CrimeDescription.Name = "CrimeDescription";
            // 
            // HasCriminalCase
            // 
            HasCriminalCase.DataPropertyName = "HasCriminalCase";
            HasCriminalCase.HeaderText = "Criminal Case";
            HasCriminalCase.MinimumWidth = 6;
            HasCriminalCase.Name = "HasCriminalCase";
            HasCriminalCase.ReadOnly = true;
            HasCriminalCase.Resizable = DataGridViewTriState.True;
            HasCriminalCase.Width = 125;
            // 
            // openStatusedCrimeBindingSource
            // 
            openStatusedCrimeBindingSource.DataSource = typeof(UiModels.OpenStatusedCrime);
            // 
            // ManageCrimesForm
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.White;
            ClientSize = new Size(1005, 453);
            Controls.Add(OpenCrimeCaseBtn);
            Controls.Add(DeleteBtn);
            Controls.Add(AddBtn);
            Controls.Add(TitleLabel);
            Controls.Add(CrimesDataGrid);
            DoubleBuffered = true;
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            Name = "ManageCrimesForm";
            ShowIcon = false;
            StartPosition = FormStartPosition.CenterScreen;
            Text = "ManageCrimes";
            Load += ManageCrimesForm_Load;
            ((System.ComponentModel.ISupportInitialize)CrimesDataGrid).EndInit();
            ((System.ComponentModel.ISupportInitialize)openStatusedCrimeBindingSource).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion
        private Label TitleLabel;
        private Button AddBtn;
        private Button DeleteBtn;
        private Button OpenCrimeCaseBtn;
        private DataGridView CrimesDataGrid;
        private BindingSource openStatusedCrimeBindingSource;
        private DataGridViewTextBoxColumn IdCrime;
        private DataGridViewTextBoxColumn CrimeDate;
        private DataGridViewTextBoxColumn CrimeTitle;
        private DataGridViewTextBoxColumn CrimeDescription;
        private DataGridViewCheckBoxColumn HasCriminalCase;
    }
}