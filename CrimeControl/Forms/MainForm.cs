namespace CrimeControl.Forms;

public partial class MainForm : Form
{
    public MainForm()
    {
        InitializeComponent();
        HandleShow();
    }

    private void HandleShow()
    {
        LabelUsername.Text = GlobalState.CurrentUser?.Login ?? "Unknown";
        LabelIsAdmin.Text = GlobalState.IsAdmin ? "Admin" : "User";
        Show();

    }
    
    private void SwapForm<T>() where T : Form, new()
    {
        var form = new T();
        form.Show();
        Hide();
        form.FormClosed += (_, _) => HandleShow();
    }
    
    private void ManageCrimesBtn_Click(object sender, EventArgs e) => SwapForm<ManageCrimesForm>();
    private void ManageCriminal_Click(object sender, EventArgs e) => SwapForm<CriminalPersonManagement>();
    private void ManageCriminalGangsBtn_Click(object sender, EventArgs e) => SwapForm<ManageCriminalGangsForm>();
    private void ManageAppUsersBtn_Click(object sender, EventArgs e) => SwapForm<ManageAppUsersForm>();
    private void showStatsBtn_Click(object sender, EventArgs e) => SwapForm<CrimeStatsForm>();
    
    
    private void MainForm_Load(object sender, EventArgs e)
    {
        ManageAppUsersBtn.Visible = GlobalState.IsAdmin;
        adminBox.Visible = GlobalState.IsAdmin;
    }
}