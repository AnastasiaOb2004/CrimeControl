using System.ComponentModel;

namespace CrimeControl.Forms;

partial class CriminalCaseForm
{
    /// <summary>
    /// Required designer variable.
    /// </summary>
    private IContainer components = null;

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
        components = new Container();
        DataGridViewCellStyle dataGridViewCellStyle1 = new DataGridViewCellStyle();
        DataGridViewCellStyle dataGridViewCellStyle2 = new DataGridViewCellStyle();
        DateStartPicker = new DateTimePicker();
        CrimeParticipantsGrid = new DataGridView();
        caseStatusSelector = new ComboBox();
        groupCaseStart = new GroupBox();
        groupCaseEnd = new GroupBox();
        DateEndPicker = new DateTimePicker();
        groupBox1 = new GroupBox();
        groupBox2 = new GroupBox();
        addParticipantBtn = new Button();
        deleteParticipantBtn = new Button();
        changeParticipantStatusBtn = new Button();
        judgeBtn = new Button();
        personCriminalCaseParticipantBindingSource = new BindingSource(components);
        IdCrime = new DataGridViewTextBoxColumn();
        IdPersonCriminal = new DataGridViewTextBoxColumn();
        FullName = new DataGridViewTextBoxColumn();
        StatusName = new DataGridViewTextBoxColumn();
        SentencedTo = new DataGridViewTextBoxColumn();
        Status = new DataGridViewCheckBoxColumn();
        ((ISupportInitialize)CrimeParticipantsGrid).BeginInit();
        groupCaseStart.SuspendLayout();
        groupCaseEnd.SuspendLayout();
        groupBox1.SuspendLayout();
        groupBox2.SuspendLayout();
        ((ISupportInitialize)personCriminalCaseParticipantBindingSource).BeginInit();
        SuspendLayout();
        // 
        // DateStartPicker
        // 
        DateStartPicker.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
        DateStartPicker.Location = new Point(12, 26);
        DateStartPicker.Name = "DateStartPicker";
        DateStartPicker.Size = new Size(267, 31);
        DateStartPicker.TabIndex = 5;
        DateStartPicker.ValueChanged += DateStartTimePicker_ValueChanged;
        DateStartPicker.Validating += DateStartTimePicker_Validating;
        // 
        // CrimeParticipantsGrid
        // 
        CrimeParticipantsGrid.AllowUserToAddRows = false;
        CrimeParticipantsGrid.AllowUserToDeleteRows = false;
        CrimeParticipantsGrid.AllowUserToResizeColumns = false;
        CrimeParticipantsGrid.AllowUserToResizeRows = false;
        CrimeParticipantsGrid.Anchor = AnchorStyles.Left | AnchorStyles.Right;
        CrimeParticipantsGrid.AutoGenerateColumns = false;
        CrimeParticipantsGrid.BackgroundColor = SystemColors.InactiveCaption;
        CrimeParticipantsGrid.BorderStyle = BorderStyle.None;
        CrimeParticipantsGrid.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
        dataGridViewCellStyle1.Alignment = DataGridViewContentAlignment.MiddleLeft;
        dataGridViewCellStyle1.BackColor = SystemColors.MenuText;
        dataGridViewCellStyle1.Font = new Font("Segoe UI Semibold", 10.8F, FontStyle.Bold, GraphicsUnit.Point);
        dataGridViewCellStyle1.ForeColor = Color.FromArgb(224, 224, 224);
        dataGridViewCellStyle1.SelectionBackColor = SystemColors.Highlight;
        dataGridViewCellStyle1.SelectionForeColor = SystemColors.HighlightText;
        dataGridViewCellStyle1.WrapMode = DataGridViewTriState.True;
        CrimeParticipantsGrid.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle1;
        CrimeParticipantsGrid.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
        CrimeParticipantsGrid.Columns.AddRange(new DataGridViewColumn[] { IdCrime, IdPersonCriminal, FullName, StatusName, SentencedTo, Status });
        CrimeParticipantsGrid.DataSource = personCriminalCaseParticipantBindingSource;
        CrimeParticipantsGrid.Location = new Point(6, 30);
        CrimeParticipantsGrid.MultiSelect = false;
        CrimeParticipantsGrid.Name = "CrimeParticipantsGrid";
        CrimeParticipantsGrid.ReadOnly = true;
        CrimeParticipantsGrid.RowHeadersWidth = 51;
        CrimeParticipantsGrid.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
        CrimeParticipantsGrid.Size = new Size(873, 324);
        CrimeParticipantsGrid.TabIndex = 7;
        // 
        // caseStatusSelector
        // 
        caseStatusSelector.DropDownStyle = ComboBoxStyle.DropDownList;
        caseStatusSelector.FormattingEnabled = true;
        caseStatusSelector.Items.AddRange(new object[] { "NotStarted", "Started", "Finished" });
        caseStatusSelector.Location = new Point(3, 26);
        caseStatusSelector.Name = "caseStatusSelector";
        caseStatusSelector.Size = new Size(282, 33);
        caseStatusSelector.TabIndex = 9;
        caseStatusSelector.SelectedIndexChanged += caseStatusSelector_SelectedIndexChanged;
        // 
        // groupCaseStart
        // 
        groupCaseStart.Controls.Add(DateStartPicker);
        groupCaseStart.Font = new Font("Segoe UI Semibold", 10.8F, FontStyle.Bold, GraphicsUnit.Point);
        groupCaseStart.Location = new Point(306, 3);
        groupCaseStart.Name = "groupCaseStart";
        groupCaseStart.Size = new Size(291, 65);
        groupCaseStart.TabIndex = 10;
        groupCaseStart.TabStop = false;
        groupCaseStart.Text = "Case start date";
        // 
        // groupCaseEnd
        // 
        groupCaseEnd.Controls.Add(DateEndPicker);
        groupCaseEnd.Font = new Font("Segoe UI Semibold", 10.8F, FontStyle.Bold, GraphicsUnit.Point);
        groupCaseEnd.Location = new Point(603, 3);
        groupCaseEnd.Name = "groupCaseEnd";
        groupCaseEnd.Size = new Size(291, 65);
        groupCaseEnd.TabIndex = 11;
        groupCaseEnd.TabStop = false;
        groupCaseEnd.Text = "Case end date";
        // 
        // DateEndPicker
        // 
        DateEndPicker.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
        DateEndPicker.Location = new Point(6, 26);
        DateEndPicker.Name = "DateEndPicker";
        DateEndPicker.Size = new Size(279, 31);
        DateEndPicker.TabIndex = 5;
        DateEndPicker.ValueChanged += DateEndPicker_ValueChanged;
        DateEndPicker.Validating += DateEndPicker_Validating;
        // 
        // groupBox1
        // 
        groupBox1.Controls.Add(caseStatusSelector);
        groupBox1.Font = new Font("Segoe UI Semibold", 10.8F, FontStyle.Bold, GraphicsUnit.Point);
        groupBox1.Location = new Point(9, 3);
        groupBox1.Name = "groupBox1";
        groupBox1.Size = new Size(291, 65);
        groupBox1.TabIndex = 11;
        groupBox1.TabStop = false;
        groupBox1.Text = "Status";
        // 
        // groupBox2
        // 
        groupBox2.Controls.Add(CrimeParticipantsGrid);
        groupBox2.Font = new Font("Segoe UI Semibold", 10.8F, FontStyle.Bold, GraphicsUnit.Point);
        groupBox2.Location = new Point(2, 132);
        groupBox2.Name = "groupBox2";
        groupBox2.Size = new Size(885, 346);
        groupBox2.TabIndex = 12;
        groupBox2.TabStop = false;
        groupBox2.Text = "Participants";
        // 
        // addParticipantBtn
        // 
        addParticipantBtn.Anchor = AnchorStyles.Top | AnchorStyles.Right;
        addParticipantBtn.Font = new Font("Segoe UI", 10F, FontStyle.Regular, GraphicsUnit.Point);
        addParticipantBtn.Location = new Point(694, 96);
        addParticipantBtn.Name = "addParticipantBtn";
        addParticipantBtn.Size = new Size(187, 30);
        addParticipantBtn.TabIndex = 23;
        addParticipantBtn.Text = "Add Participant";
        addParticipantBtn.UseVisualStyleBackColor = true;
        addParticipantBtn.Click += addParticipantBtn_Click;
        // 
        // deleteParticipantBtn
        // 
        deleteParticipantBtn.Anchor = AnchorStyles.Top | AnchorStyles.Right;
        deleteParticipantBtn.Font = new Font("Segoe UI", 10F, FontStyle.Regular, GraphicsUnit.Point);
        deleteParticipantBtn.Location = new Point(501, 96);
        deleteParticipantBtn.Name = "deleteParticipantBtn";
        deleteParticipantBtn.Size = new Size(187, 30);
        deleteParticipantBtn.TabIndex = 24;
        deleteParticipantBtn.Text = "Delete Participant";
        deleteParticipantBtn.UseVisualStyleBackColor = true;
        deleteParticipantBtn.Click += deleteParticipantBtn_Click;
        // 
        // changeParticipantStatusBtn
        // 
        changeParticipantStatusBtn.Anchor = AnchorStyles.Top | AnchorStyles.Right;
        changeParticipantStatusBtn.Font = new Font("Segoe UI", 10F, FontStyle.Regular, GraphicsUnit.Point);
        changeParticipantStatusBtn.Location = new Point(262, 96);
        changeParticipantStatusBtn.Name = "changeParticipantStatusBtn";
        changeParticipantStatusBtn.Size = new Size(233, 30);
        changeParticipantStatusBtn.TabIndex = 25;
        changeParticipantStatusBtn.Text = "Change Participant Status";
        changeParticipantStatusBtn.UseVisualStyleBackColor = true;
        changeParticipantStatusBtn.Click += changeParticipantStatusBtn_Click;
        // 
        // judgeBtn
        // 
        judgeBtn.Anchor = AnchorStyles.Top | AnchorStyles.Right;
        judgeBtn.Font = new Font("Segoe UI", 10F, FontStyle.Regular, GraphicsUnit.Point);
        judgeBtn.Location = new Point(136, 96);
        judgeBtn.Name = "judgeBtn";
        judgeBtn.Size = new Size(120, 30);
        judgeBtn.TabIndex = 26;
        judgeBtn.Text = "Judge";
        judgeBtn.UseVisualStyleBackColor = true;
        judgeBtn.Click += judgeBtn_Click;
        // 
        // personCriminalCaseParticipantBindingSource
        // 
        personCriminalCaseParticipantBindingSource.DataSource = typeof(UiModels.PersonCriminalCaseParticipant);
        // 
        // IdCrime
        // 
        IdCrime.DataPropertyName = "IdCrime";
        IdCrime.HeaderText = "IdCrime";
        IdCrime.MinimumWidth = 6;
        IdCrime.Name = "IdCrime";
        IdCrime.ReadOnly = true;
        IdCrime.Width = 125;
        // 
        // IdPersonCriminal
        // 
        IdPersonCriminal.DataPropertyName = "IdPersonCriminal";
        IdPersonCriminal.HeaderText = "IdCriminal";
        IdPersonCriminal.MinimumWidth = 6;
        IdPersonCriminal.Name = "IdPersonCriminal";
        IdPersonCriminal.ReadOnly = true;
        IdPersonCriminal.Width = 125;
        // 
        // FullName
        // 
        FullName.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
        FullName.DataPropertyName = "FullName";
        FullName.HeaderText = "FullName";
        FullName.MinimumWidth = 6;
        FullName.Name = "FullName";
        FullName.ReadOnly = true;
        // 
        // StatusName
        // 
        StatusName.DataPropertyName = "StatusName";
        StatusName.HeaderText = "Status";
        StatusName.MinimumWidth = 6;
        StatusName.Name = "StatusName";
        StatusName.ReadOnly = true;
        StatusName.Width = 125;
        // 
        // SentencedTo
        // 
        SentencedTo.DataPropertyName = "SentencedTo";
        dataGridViewCellStyle2.Format = "d";
        dataGridViewCellStyle2.NullValue = null;
        SentencedTo.DefaultCellStyle = dataGridViewCellStyle2;
        SentencedTo.HeaderText = "SentencedTo";
        SentencedTo.MinimumWidth = 6;
        SentencedTo.Name = "SentencedTo";
        SentencedTo.ReadOnly = true;
        SentencedTo.Width = 125;
        // 
        // Status
        // 
        Status.DataPropertyName = "Status";
        Status.HeaderText = "Status";
        Status.MinimumWidth = 6;
        Status.Name = "Status";
        Status.ReadOnly = true;
        Status.Visible = false;
        Status.Width = 125;
        // 
        // CriminalCaseForm
        // 
        AutoScaleDimensions = new SizeF(8F, 20F);
        AutoScaleMode = AutoScaleMode.Font;
        ClientSize = new Size(899, 481);
        Controls.Add(judgeBtn);
        Controls.Add(changeParticipantStatusBtn);
        Controls.Add(deleteParticipantBtn);
        Controls.Add(addParticipantBtn);
        Controls.Add(groupBox2);
        Controls.Add(groupBox1);
        Controls.Add(groupCaseEnd);
        Controls.Add(groupCaseStart);
        FormBorderStyle = FormBorderStyle.FixedSingle;
        Name = "CriminalCaseForm";
        Text = "Criminal Case";
        Load += CriminalCaseForm_Load;
        ((ISupportInitialize)CrimeParticipantsGrid).EndInit();
        groupCaseStart.ResumeLayout(false);
        groupCaseEnd.ResumeLayout(false);
        groupBox1.ResumeLayout(false);
        groupBox2.ResumeLayout(false);
        ((ISupportInitialize)personCriminalCaseParticipantBindingSource).EndInit();
        ResumeLayout(false);
    }

    #endregion
    private DateTimePicker DateStartPicker;
    private DataGridView CrimeParticipantsGrid;
    private ComboBox caseStatusSelector;
    private GroupBox groupCaseStart;
    private GroupBox groupCaseEnd;
    private DateTimePicker DateEndPicker;
    private GroupBox groupBox1;
    private GroupBox groupBox2;
    private Button addParticipantBtn;
    private Button deleteParticipantBtn;
    private Button changeParticipantStatusBtn;
    private Button judgeBtn;
    private DataGridViewTextBoxColumn IdCrime;
    private DataGridViewTextBoxColumn IdPersonCriminal;
    private DataGridViewTextBoxColumn FullName;
    private DataGridViewTextBoxColumn StatusName;
    private DataGridViewTextBoxColumn SentencedTo;
    private DataGridViewCheckBoxColumn Status;
    private BindingSource personCriminalCaseParticipantBindingSource;
}