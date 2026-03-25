using System.ComponentModel;
using System.Diagnostics;
using CrimeControl.Models;
using CrimeControl.Services;

namespace CrimeControl.Forms;

public partial class CriminalPersonManagement : Form {
    private static bool HasEditAccess => GlobalState.IsAdmin;
    private readonly IPersonCriminalApiClient _apiClient = new PersonCriminalApiProxy();
    private readonly BindingList<PersonCriminal> _criminals = new();

    public CriminalPersonManagement() => InitializeComponent();

    private PersonCriminal? SelectedCriminal => CrimesDataGrid.SelectedRows.Count != 1
        ? null
        : _criminals[CrimesDataGrid.SelectedRows[0].Index];

    private enum Filter {
        NotArchived,
        Archived,
        Alive,
        Dead,
        All
    }

    private Filter CurrentFilter =>
        Enum.Parse<Filter>(filterBox.SelectedItem?.ToString() ?? "All");

    private void InitializeFilterBox() {
        filterBox.Items.AddRange(Enum.GetNames<Filter>().Cast<object>().ToArray());
        filterBox.SelectedIndex = 0;
    }

    private IEnumerable<PersonCriminal> FilterCrimes(IEnumerable<PersonCriminal> crimes) {
        return CurrentFilter switch {
            Filter.NotArchived => crimes.Where(crime => !crime.IsArchive),
            Filter.Archived => crimes.Where(crime => crime.IsArchive),
            Filter.Alive => crimes.Where(crime => !crime.IsDead),
            Filter.Dead => crimes.Where(crime => crime.IsDead),
            Filter.All => crimes,
            _ => crimes
        };
    }

    private async Task UpdateCrimesList() {
        var dbCrimes = await _apiClient.GetAllAsync() ?? new List<PersonCriminal>();
        _criminals.Clear();
        foreach (var crime in FilterCrimes(dbCrimes))
            _criminals.Add(crime);

        CrimesDataGrid.ReadOnly = !HasEditAccess;
        TitleLabel.Text = $@"Manage criminals ({_criminals.Count})";
    }

    private async void CriminalPersonManagement_Load(object sender, EventArgs e) {
        CrimesDataGrid.DataSource = _criminals;
        CrimesDataGrid.SelectionChanged += CrimesDataGrid_SelectionChanged;
        DeleteBtn.Enabled = false;
        showImageBtn.Enabled = false;
        InitializeFilterBox();
        await UpdateCrimesList();
        CrimesDataGrid.ClearSelection();
    }

    private async void AddBtn_Click(object sender, EventArgs e) {
        var newCriminal = PersonCriminal.New();
        await _apiClient.AddAsync(newCriminal);
        await UpdateCrimesList();
    }

    private async void DeleteBtn_Click(object sender, EventArgs e) {
        if (SelectedCriminal is null) return;

        if (!SelectedCriminal.IsDead) {
            MessageBox.Show("You cannot delete a criminal that is not dead", "Error",
                MessageBoxButtons.OK, MessageBoxIcon.Error);
            return;
        }

        await _apiClient.DeleteAsync(SelectedCriminal.IdCriminal);
        await UpdateCrimesList();
    }

    private async void filterBox_SelectedIndexChanged(object sender, EventArgs e) {
        await UpdateCrimesList();
    }

    private async void CrimesDataGrid_CellValueChanged(object sender, DataGridViewCellEventArgs e) {
        if (!HasEditAccess || e.RowIndex < 0 || e.RowIndex >= _criminals.Count) return;
        var updated = _criminals[e.RowIndex];
        await _apiClient.UpdateAsync(updated.IdCriminal, updated);
    }

    private void showImageBtn_Click(object sender, EventArgs e) {
        if (SelectedCriminal is null || string.IsNullOrWhiteSpace(SelectedCriminal.PhotoUrl)) return;

        var form = new PhotoShowForm(SelectedCriminal.PhotoUrl);
        form.Show();
        Enabled = false;
        form.FormClosed += (_, _) => Enabled = true;
    }

    private void CrimesDataGrid_SelectionChanged(object sender, EventArgs e) {
        DeleteBtn.Enabled = SelectedCriminal is not null && HasEditAccess;
        showImageBtn.Enabled = SelectedCriminal is not null && !string.IsNullOrWhiteSpace(SelectedCriminal?.PhotoUrl);
    }
}
