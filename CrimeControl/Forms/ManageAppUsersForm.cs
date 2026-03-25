using System.ComponentModel;
using CrimeControl.Models;
using CrimeControl.Repository;

namespace CrimeControl.Forms
{
    public partial class ManageAppUsersForm : Form
    {
        private readonly AppUserRepository _userRepository = new(Program.Configuration);
        private readonly BindingList<AppUser> _users = new();

        private AppUser? SelectedUser
        {
            get
            {
                if (CrimesDataGrid.SelectedRows.Count != 1) return null;
                var selectedRow = CrimesDataGrid.SelectedRows[0];
                return selectedRow.DataBoundItem as AppUser;
            }
        }

        public ManageAppUsersForm()
        {
            if (!GlobalState.IsAdmin)
                throw new InvalidOperationException("Only admin can access this form");
            InitializeComponent();
        }


        private async Task UpdateAppUsersList()
        {
            _users.Clear();
            foreach (var user in await _userRepository.GetAll())
            {
                _users.Add(user);
            }

            TitleLabel.Text = $@"Manage app users ({_users.Count})";
        }


        private void ConfigureEdit()
        {
            CrimesDataGrid.SelectionChanged += (_, _) =>
                DeleteBtn.Enabled = SelectedUser is not null &&
                                    SelectedUser.AppUserId != GlobalState.CurrentUser?.AppUserId;

            CrimesDataGrid.CellValidating += (_, args) =>
            {
                var loginIndex = loginDataGridViewTextBoxColumn.Index;
                var passwordIndex = passwordDataGridViewTextBoxColumn.Index;
                var isAdminIndex = isAdminDataGridViewCheckBoxColumn.Index;

                if (args.ColumnIndex == loginIndex && string.IsNullOrWhiteSpace(args.FormattedValue.ToString()))
                {
                    args.Cancel = true;
                    CrimesDataGrid.Rows[args.RowIndex].ErrorText = "Login cannot be empty";
                    return;
                }

                if (args.ColumnIndex == passwordIndex && string.IsNullOrWhiteSpace(args.FormattedValue.ToString()))
                {
                    args.Cancel = true;
                    CrimesDataGrid.Rows[args.RowIndex].ErrorText = "Password cannot be empty";
                    return;
                }

                if (args.ColumnIndex == isAdminIndex &&
                    (_users[args.RowIndex].AppUserId == GlobalState.CurrentUser?.AppUserId && !(bool)args.FormattedValue))
                {
                    args.Cancel = true;
                    CrimesDataGrid.Rows[args.RowIndex].ErrorText = "Cannot change your own admin status";
                    return;
                }

                CrimesDataGrid.Rows[args.RowIndex].ErrorText = "";
            };

            CrimesDataGrid.CellValueChanged += async (_, args) =>
            {
                if (args.RowIndex < 0 || args.RowIndex >= _users.Count) return;
                var editedUser = _users[args.RowIndex];
                await _userRepository.Update(_users[args.RowIndex]);

                if (GlobalState.CurrentUser?.AppUserId == editedUser.AppUserId)
                {
                    GlobalState.CurrentUser = editedUser;
                }
            };
        }

        private async void ManageCrimesForm_Load(object sender, EventArgs e)
        {
            CrimesDataGrid.DataSource = _users;
            await UpdateAppUsersList();
            ConfigureEdit();
        }


        private async void AddBtn_Click(object sender, EventArgs e)
        {
            await _userRepository.Add(AppUser.New());
            await UpdateAppUsersList();
        }

        private async void DeleteBtn_Click(object sender, EventArgs e)
        {
            if (SelectedUser is null) return;
            await _userRepository.Delete(SelectedUser.AppUserId);
            await UpdateAppUsersList();
        }
    }
}