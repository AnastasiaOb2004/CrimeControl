using CrimeControl.Repository;

namespace CrimeControl.Forms {
    public partial class LoginForm : Form {
        private readonly AppUserRepository _userRepository = new(Program.Configuration);
        public LoginForm() => InitializeComponent();

        private (string Login, string Password) CurrentCredentials => (LoginTextBox.Text, PasswordTextBox.Text);

        private bool IsCredentialsValid => !string.IsNullOrWhiteSpace(CurrentCredentials.Login) &&
                                           !string.IsNullOrWhiteSpace(CurrentCredentials.Password);

        private async void LoginBtn_Click(object sender, EventArgs e) {
            if (!IsCredentialsValid) {
                MessageBox.Show(@"Login and password are required");
                return;
            }

            var appUser =
                await _userRepository.FindByCredentials(CurrentCredentials.Login, CurrentCredentials.Password);
            if (appUser == null) {
                MessageBox.Show(@"Invalid login or password");
                return;
            }

            GlobalState.CurrentUser = appUser;
            MoveToMainForm();
        }

        private void MoveToMainForm() {
            var mainForm = new MainForm();
            mainForm.Show();
            Hide();
            mainForm.FormClosed += (_, _) => Close();
        }

        private void LoginForm_Load(object sender, EventArgs e) {

        }
    }
}