using System.ComponentModel;
using System.Windows.Forms.DataVisualization.Charting;

namespace CrimeControl.Forms;

partial class CrimeStatsForm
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
    private void InitializeComponent() {
        backgroundWorker1 = new BackgroundWorker();
        chartPanel1 = new Panel();
        chartPanel2 = new Panel();
        chartPanel3 = new Panel();
        chartPanel4 = new Panel();
        SuspendLayout();
        // 
        // chartPanel1
        // 
        chartPanel1.BackColor = SystemColors.ControlDark;
        chartPanel1.Location = new Point(1, 1);
        chartPanel1.Name = "chartPanel1";
        chartPanel1.Size = new Size(479, 443);
        chartPanel1.TabIndex = 0;
        // 
        // chartPanel2
        // 
        chartPanel2.Anchor = AnchorStyles.Top | AnchorStyles.Right;
        chartPanel2.Location = new Point(486, 1);
        chartPanel2.Name = "chartPanel2";
        chartPanel2.Size = new Size(479, 443);
        chartPanel2.TabIndex = 1;
        // 
        // chartPanel3
        // 
        chartPanel3.BackColor = SystemColors.ControlDark;
        chartPanel3.Location = new Point(486, 450);
        chartPanel3.Name = "chartPanel3";
        chartPanel3.Size = new Size(479, 443);
        chartPanel3.TabIndex = 2;
        // 
        // chartPanel4
        // 
        chartPanel4.Anchor = AnchorStyles.Top | AnchorStyles.Right;
        chartPanel4.Location = new Point(1, 450);
        chartPanel4.Name = "chartPanel4";
        chartPanel4.Size = new Size(479, 443);
        chartPanel4.TabIndex = 3;
        // 
        // CrimeStatsForm
        // 
        AutoScaleDimensions = new SizeF(8F, 20F);
        AutoScaleMode = AutoScaleMode.Font;
        ClientSize = new Size(966, 895);
        Controls.Add(chartPanel4);
        Controls.Add(chartPanel3);
        Controls.Add(chartPanel2);
        Controls.Add(chartPanel1);
        Name = "CrimeStatsForm";
        Text = "CrimeStatsForm";
        Load += CrimeStatsForm_Load;
        ResumeLayout(false);
    }

    #endregion
    private BackgroundWorker backgroundWorker1;
    private Panel chartPanel1;
    private Panel chartPanel2;
    private Panel chartPanel3;
    private Panel chartPanel4;
}