namespace CrimeControl.Forms;

partial class MainForm
{
    /// <summary>
    ///  Required designer variable.
    /// </summary>
    private System.ComponentModel.IContainer components = null;

    /// <summary>
    ///  Clean up any resources being used.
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
    ///  Required method for Designer support - do not modify
    ///  the contents of this method with the code editor.
    /// </summary>
    private void InitializeComponent()
    {
        ManageCrimesBtn = new Button();
        WelcomeLable = new Label();
        LabelUsername = new Label();
        LabelIsAdmin = new Label();
        ManageCriminalBtn = new Button();
        ManageCriminalGangsBtn = new Button();
        ManageAppUsersBtn = new Button();
        showStatsBtn = new Button();
        adminBox = new GroupBox();
        groupBox1 = new GroupBox();
        groupBox2 = new GroupBox();
        adminBox.SuspendLayout();
        groupBox1.SuspendLayout();
        groupBox2.SuspendLayout();
        SuspendLayout();
        // 
        // ManageCrimesBtn
        // 
        ManageCrimesBtn.Location = new Point(20, 32);
        ManageCrimesBtn.Name = "ManageCrimesBtn";
        ManageCrimesBtn.Size = new Size(251, 60);
        ManageCrimesBtn.TabIndex = 0;
        ManageCrimesBtn.Text = "Crimes";
        ManageCrimesBtn.UseVisualStyleBackColor = true;
        ManageCrimesBtn.Click += ManageCrimesBtn_Click;
        // 
        // WelcomeLable
        // 
        WelcomeLable.AutoSize = true;
        WelcomeLable.Font = new Font("Segoe UI", 16.2F, FontStyle.Bold, GraphicsUnit.Point);
        WelcomeLable.Location = new Point(12, 9);
        WelcomeLable.Name = "WelcomeLable";
        WelcomeLable.Size = new Size(373, 38);
        WelcomeLable.TabIndex = 1;
        WelcomeLable.Text = "Welcome to file of Interpol";
        // 
        // LabelUsername
        // 
        LabelUsername.Anchor = AnchorStyles.Top | AnchorStyles.Right;
        LabelUsername.Font = new Font("Segoe UI", 16.2F, FontStyle.Bold, GraphicsUnit.Point);
        LabelUsername.Location = new Point(523, 9);
        LabelUsername.Name = "LabelUsername";
        LabelUsername.Size = new Size(365, 38);
        LabelUsername.TabIndex = 2;
        LabelUsername.Text = "Username";
        LabelUsername.TextAlign = ContentAlignment.TopRight;
        // 
        // LabelIsAdmin
        // 
        LabelIsAdmin.Anchor = AnchorStyles.Top | AnchorStyles.Right;
        LabelIsAdmin.Font = new Font("Segoe UI", 16.2F, FontStyle.Bold, GraphicsUnit.Point);
        LabelIsAdmin.Location = new Point(523, 64);
        LabelIsAdmin.Name = "LabelIsAdmin";
        LabelIsAdmin.Size = new Size(365, 38);
        LabelIsAdmin.TabIndex = 3;
        LabelIsAdmin.Text = "IsAdmin";
        LabelIsAdmin.TextAlign = ContentAlignment.TopRight;
        // 
        // ManageCriminalBtn
        // 
        ManageCriminalBtn.Location = new Point(20, 98);
        ManageCriminalBtn.Name = "ManageCriminalBtn";
        ManageCriminalBtn.Size = new Size(251, 60);
        ManageCriminalBtn.TabIndex = 4;
        ManageCriminalBtn.Text = "Criminals";
        ManageCriminalBtn.UseVisualStyleBackColor = true;
        ManageCriminalBtn.Click += ManageCriminal_Click;
        // 
        // ManageCriminalGangsBtn
        // 
        ManageCriminalGangsBtn.Location = new Point(20, 164);
        ManageCriminalGangsBtn.Name = "ManageCriminalGangsBtn";
        ManageCriminalGangsBtn.Size = new Size(251, 60);
        ManageCriminalGangsBtn.TabIndex = 5;
        ManageCriminalGangsBtn.Text = "Criminal Gangs";
        ManageCriminalGangsBtn.UseVisualStyleBackColor = true;
        ManageCriminalGangsBtn.Click += ManageCriminalGangsBtn_Click;
        // 
        // ManageAppUsersBtn
        // 
        ManageAppUsersBtn.Location = new Point(37, 45);
        ManageAppUsersBtn.Name = "ManageAppUsersBtn";
        ManageAppUsersBtn.Size = new Size(251, 60);
        ManageAppUsersBtn.TabIndex = 6;
        ManageAppUsersBtn.Text = "Manage App Users";
        ManageAppUsersBtn.UseVisualStyleBackColor = true;
        ManageAppUsersBtn.Click += ManageAppUsersBtn_Click;
        // 
        // showStatsBtn
        // 
        showStatsBtn.Location = new Point(20, 47);
        showStatsBtn.Name = "showStatsBtn";
        showStatsBtn.Size = new Size(251, 60);
        showStatsBtn.TabIndex = 7;
        showStatsBtn.Text = "Show Stats";
        showStatsBtn.UseVisualStyleBackColor = true;
        showStatsBtn.Click += showStatsBtn_Click;
        // 
        // adminBox
        // 
        adminBox.Controls.Add(ManageAppUsersBtn);
        adminBox.Location = new Point(560, 305);
        adminBox.Name = "adminBox";
        adminBox.Size = new Size(328, 133);
        adminBox.TabIndex = 8;
        adminBox.TabStop = false;
        adminBox.Text = "Admin Tools";
        // 
        // groupBox1
        // 
        groupBox1.Controls.Add(ManageCriminalBtn);
        groupBox1.Controls.Add(ManageCrimesBtn);
        groupBox1.Controls.Add(ManageCriminalGangsBtn);
        groupBox1.Location = new Point(12, 50);
        groupBox1.Name = "groupBox1";
        groupBox1.Size = new Size(298, 247);
        groupBox1.TabIndex = 9;
        groupBox1.TabStop = false;
        groupBox1.Text = "Database";
        // 
        // groupBox2
        // 
        groupBox2.Controls.Add(showStatsBtn);
        groupBox2.Location = new Point(12, 303);
        groupBox2.Name = "groupBox2";
        groupBox2.Size = new Size(298, 133);
        groupBox2.TabIndex = 9;
        groupBox2.TabStop = false;
        groupBox2.Text = "Report";
        // 
        // MainForm
        // 
        AutoScaleDimensions = new SizeF(9F, 20F);
        AutoScaleMode = AutoScaleMode.Font;
        ClientSize = new Size(900, 450);
        Controls.Add(groupBox2);
        Controls.Add(groupBox1);
        Controls.Add(adminBox);
        Controls.Add(LabelIsAdmin);
        Controls.Add(LabelUsername);
        Controls.Add(WelcomeLable);
        Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point);
        FormBorderStyle = FormBorderStyle.FixedSingle;
        MaximizeBox = false;
        Name = "MainForm";
        ShowIcon = false;
        StartPosition = FormStartPosition.CenterScreen;
        Text = "Crime Control";
        TopMost = true;
        Load += MainForm_Load;
        adminBox.ResumeLayout(false);
        groupBox1.ResumeLayout(false);
        groupBox2.ResumeLayout(false);
        ResumeLayout(false);
        PerformLayout();
    }

    #endregion

    private Button ManageCrimesBtn;
    private Label WelcomeLable;
    private Label LabelUsername;
    private Label LabelIsAdmin;
    private Button ManageCriminalBtn;
    private Button ManageCriminalGangsBtn;
    private Button ManageAppUsersBtn;
    private Button showStatsBtn;
    private GroupBox adminBox;
    private GroupBox groupBox1;
    private GroupBox groupBox2;
}