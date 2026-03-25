using System.ComponentModel;

namespace CrimeControl.Forms;

partial class JudgmentForm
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
        groupBox2 = new GroupBox();
        CrimeParticipantsGrid = new DataGridView();
        personCriminalCaseParticipantBindingSource = new BindingSource(components);
        groupCaseStart = new GroupBox();
        DateSentencedPicker = new DateTimePicker();
        groupBox1 = new GroupBox();
        SelectedLabel = new Label();
        judgeBtb = new Button();
        idCrimeDataGridViewTextBoxColumn = new DataGridViewTextBoxColumn();
        idPersonCriminalDataGridViewTextBoxColumn = new DataGridViewTextBoxColumn();
        fullNameDataGridViewTextBoxColumn = new DataGridViewTextBoxColumn();
        statusNameDataGridViewTextBoxColumn = new DataGridViewTextBoxColumn();
        sentencedToDataGridViewTextBoxColumn = new DataGridViewTextBoxColumn();
        statusDataGridViewCheckBoxColumn = new DataGridViewCheckBoxColumn();
        groupBox2.SuspendLayout();
        ((ISupportInitialize)CrimeParticipantsGrid).BeginInit();
        ((ISupportInitialize)personCriminalCaseParticipantBindingSource).BeginInit();
        groupCaseStart.SuspendLayout();
        groupBox1.SuspendLayout();
        SuspendLayout();
        // 
        // groupBox2
        // 
        groupBox2.Controls.Add(CrimeParticipantsGrid);
        groupBox2.Font = new Font("Segoe UI Semibold", 10.8F, FontStyle.Bold, GraphicsUnit.Point);
        groupBox2.Location = new Point(0, 71);
        groupBox2.Name = "groupBox2";
        groupBox2.Size = new Size(953, 377);
        groupBox2.TabIndex = 13;
        groupBox2.TabStop = false;
        groupBox2.Text = "Participants";
        // 
        // CrimeParticipantsGrid
        // 
        CrimeParticipantsGrid.AllowUserToAddRows = false;
        CrimeParticipantsGrid.AllowUserToDeleteRows = false;
        CrimeParticipantsGrid.AllowUserToResizeColumns = false;
        CrimeParticipantsGrid.AllowUserToResizeRows = false;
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
        CrimeParticipantsGrid.Columns.AddRange(new DataGridViewColumn[] { idCrimeDataGridViewTextBoxColumn, idPersonCriminalDataGridViewTextBoxColumn, fullNameDataGridViewTextBoxColumn, statusNameDataGridViewTextBoxColumn, sentencedToDataGridViewTextBoxColumn, statusDataGridViewCheckBoxColumn });
        CrimeParticipantsGrid.DataSource = personCriminalCaseParticipantBindingSource;
        CrimeParticipantsGrid.Dock = DockStyle.Fill;
        CrimeParticipantsGrid.Location = new Point(3, 27);
        CrimeParticipantsGrid.MultiSelect = false;
        CrimeParticipantsGrid.Name = "CrimeParticipantsGrid";
        CrimeParticipantsGrid.ReadOnly = true;
        CrimeParticipantsGrid.RowHeadersWidth = 51;
        CrimeParticipantsGrid.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
        CrimeParticipantsGrid.Size = new Size(947, 347);
        CrimeParticipantsGrid.TabIndex = 7;
        // 
        // personCriminalCaseParticipantBindingSource
        // 
        personCriminalCaseParticipantBindingSource.DataSource = typeof(UiModels.PersonCriminalCaseParticipant);
        // 
        // groupCaseStart
        // 
        groupCaseStart.Controls.Add(DateSentencedPicker);
        groupCaseStart.Font = new Font("Segoe UI Semibold", 10.8F, FontStyle.Bold, GraphicsUnit.Point);
        groupCaseStart.Location = new Point(392, 0);
        groupCaseStart.Name = "groupCaseStart";
        groupCaseStart.Size = new Size(291, 65);
        groupCaseStart.TabIndex = 15;
        groupCaseStart.TabStop = false;
        groupCaseStart.Text = "SentencedTo";
        // 
        // DateSentencedPicker
        // 
        DateSentencedPicker.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
        DateSentencedPicker.Location = new Point(12, 26);
        DateSentencedPicker.Name = "DateSentencedPicker";
        DateSentencedPicker.Size = new Size(273, 31);
        DateSentencedPicker.TabIndex = 5;
        DateSentencedPicker.ValueChanged += DateSentencedPicker_ValueChanged;
        DateSentencedPicker.Validating += DateSentencedPicker_Validating;
        // 
        // groupBox1
        // 
        groupBox1.Controls.Add(SelectedLabel);
        groupBox1.Font = new Font("Segoe UI Semibold", 10.8F, FontStyle.Bold, GraphicsUnit.Point);
        groupBox1.Location = new Point(12, 0);
        groupBox1.Name = "groupBox1";
        groupBox1.Size = new Size(374, 65);
        groupBox1.TabIndex = 16;
        groupBox1.TabStop = false;
        groupBox1.Text = "Selected";
        // 
        // SelectedLabel
        // 
        SelectedLabel.AutoSize = true;
        SelectedLabel.Font = new Font("Microsoft Sans Serif", 16.2F, FontStyle.Bold, GraphicsUnit.Point);
        SelectedLabel.Location = new Point(3, 25);
        SelectedLabel.Margin = new Padding(0);
        SelectedLabel.Name = "SelectedLabel";
        SelectedLabel.Size = new Size(134, 32);
        SelectedLabel.TabIndex = 2;
        SelectedLabel.Text = "Selected";
        // 
        // judgeBtb
        // 
        judgeBtb.Anchor = AnchorStyles.Top | AnchorStyles.Right;
        judgeBtb.Font = new Font("Segoe UI", 10F, FontStyle.Regular, GraphicsUnit.Point);
        judgeBtb.Location = new Point(755, 35);
        judgeBtb.Name = "judgeBtb";
        judgeBtb.Size = new Size(187, 30);
        judgeBtb.TabIndex = 24;
        judgeBtb.Text = "Judge";
        judgeBtb.UseVisualStyleBackColor = true;
        judgeBtb.Click += judgeBtb_Click;
        // 
        // idCrimeDataGridViewTextBoxColumn
        // 
        idCrimeDataGridViewTextBoxColumn.DataPropertyName = "IdCrime";
        idCrimeDataGridViewTextBoxColumn.HeaderText = "IdCrime";
        idCrimeDataGridViewTextBoxColumn.MinimumWidth = 6;
        idCrimeDataGridViewTextBoxColumn.Name = "idCrimeDataGridViewTextBoxColumn";
        idCrimeDataGridViewTextBoxColumn.ReadOnly = true;
        idCrimeDataGridViewTextBoxColumn.Width = 125;
        // 
        // idPersonCriminalDataGridViewTextBoxColumn
        // 
        idPersonCriminalDataGridViewTextBoxColumn.DataPropertyName = "IdPersonCriminal";
        idPersonCriminalDataGridViewTextBoxColumn.HeaderText = "IdPersonCriminal";
        idPersonCriminalDataGridViewTextBoxColumn.MinimumWidth = 6;
        idPersonCriminalDataGridViewTextBoxColumn.Name = "idPersonCriminalDataGridViewTextBoxColumn";
        idPersonCriminalDataGridViewTextBoxColumn.ReadOnly = true;
        idPersonCriminalDataGridViewTextBoxColumn.Width = 125;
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
        // statusNameDataGridViewTextBoxColumn
        // 
        statusNameDataGridViewTextBoxColumn.DataPropertyName = "StatusName";
        statusNameDataGridViewTextBoxColumn.HeaderText = "StatusName";
        statusNameDataGridViewTextBoxColumn.MinimumWidth = 6;
        statusNameDataGridViewTextBoxColumn.Name = "statusNameDataGridViewTextBoxColumn";
        statusNameDataGridViewTextBoxColumn.ReadOnly = true;
        statusNameDataGridViewTextBoxColumn.Visible = false;
        statusNameDataGridViewTextBoxColumn.Width = 125;
        // 
        // sentencedToDataGridViewTextBoxColumn
        // 
        sentencedToDataGridViewTextBoxColumn.DataPropertyName = "SentencedTo";
        dataGridViewCellStyle2.Format = "d";
        dataGridViewCellStyle2.NullValue = "Unset";
        sentencedToDataGridViewTextBoxColumn.DefaultCellStyle = dataGridViewCellStyle2;
        sentencedToDataGridViewTextBoxColumn.HeaderText = "SentencedTo";
        sentencedToDataGridViewTextBoxColumn.MinimumWidth = 6;
        sentencedToDataGridViewTextBoxColumn.Name = "sentencedToDataGridViewTextBoxColumn";
        sentencedToDataGridViewTextBoxColumn.ReadOnly = true;
        sentencedToDataGridViewTextBoxColumn.Width = 125;
        // 
        // statusDataGridViewCheckBoxColumn
        // 
        statusDataGridViewCheckBoxColumn.DataPropertyName = "Status";
        statusDataGridViewCheckBoxColumn.HeaderText = "Status";
        statusDataGridViewCheckBoxColumn.MinimumWidth = 6;
        statusDataGridViewCheckBoxColumn.Name = "statusDataGridViewCheckBoxColumn";
        statusDataGridViewCheckBoxColumn.ReadOnly = true;
        statusDataGridViewCheckBoxColumn.Visible = false;
        statusDataGridViewCheckBoxColumn.Width = 125;
        // 
        // JudgmentForm
        // 
        AutoScaleDimensions = new SizeF(8F, 20F);
        AutoScaleMode = AutoScaleMode.Font;
        ClientSize = new Size(954, 450);
        Controls.Add(judgeBtb);
        Controls.Add(groupBox1);
        Controls.Add(groupCaseStart);
        Controls.Add(groupBox2);
        FormBorderStyle = FormBorderStyle.FixedSingle;
        MaximizeBox = false;
        Name = "JudgmentForm";
        ShowIcon = false;
        Text = "JudgmentForm";
        Load += JudgmentForm_Load;
        groupBox2.ResumeLayout(false);
        ((ISupportInitialize)CrimeParticipantsGrid).EndInit();
        ((ISupportInitialize)personCriminalCaseParticipantBindingSource).EndInit();
        groupCaseStart.ResumeLayout(false);
        groupBox1.ResumeLayout(false);
        groupBox1.PerformLayout();
        ResumeLayout(false);
    }

    #endregion

    private GroupBox groupBox2;
    private DataGridView CrimeParticipantsGrid;
    private GroupBox groupCaseStart;
    private DateTimePicker DateSentencedPicker;
    private GroupBox groupBox1;
    private Label SelectedLabel;
    private Button judgeBtb;
    private BindingSource personCriminalCaseParticipantBindingSource;
    private DataGridViewTextBoxColumn idCrimeDataGridViewTextBoxColumn;
    private DataGridViewTextBoxColumn idPersonCriminalDataGridViewTextBoxColumn;
    private DataGridViewTextBoxColumn fullNameDataGridViewTextBoxColumn;
    private DataGridViewTextBoxColumn statusNameDataGridViewTextBoxColumn;
    private DataGridViewTextBoxColumn sentencedToDataGridViewTextBoxColumn;
    private DataGridViewCheckBoxColumn statusDataGridViewCheckBoxColumn;
}