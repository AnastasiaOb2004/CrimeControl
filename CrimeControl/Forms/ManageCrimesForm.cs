using System.ComponentModel;
using CrimeControl.Models;
using CrimeControl.Repository;
using CrimeControl.UiModels;

namespace CrimeControl.Forms;

public partial class ManageCrimesForm : Form
{
    private readonly CrimeRepository _crimeRepository = new(Program.Configuration);
    private readonly CriminalCaseRepository _criminalCaseRepository = new(Program.Configuration);

    private readonly BindingList<OpenStatusedCrime> _crimes = new();
    private static bool HasEditAccess => GlobalState.IsAdmin;

    private OpenStatusedCrime? SelectedCrime => CrimesDataGrid.SelectedRows.Count == 1
        ? CrimesDataGrid.SelectedRows[0].DataBoundItem as OpenStatusedCrime
        : null;

    public ManageCrimesForm() => InitializeComponent();

    private async Task UpdateCrimesList()
    {
        var dbCrimes = await _crimeRepository.GetOpenStatusedCrimes();
        _crimes.Clear();
        foreach (var crime in dbCrimes)
            _crimes.Add(crime);
            
        CrimesDataGrid.ReadOnly = !HasEditAccess;
        TitleLabel.Text = $@"Manage crimes ({_crimes.Count})";
    }


    private void ConfigureEdit()
    {
        CrimesDataGrid.CellValidating += (_, args) =>
        {
            if (args.ColumnIndex == CrimeDate.Index)
            {
                var isInvalid = !DateTime.TryParse(args.FormattedValue.ToString(), out var _);
                args.Cancel = isInvalid;
                CrimesDataGrid.Rows[args.RowIndex].ErrorText = isInvalid ? "Invalid date" : string.Empty;
                return;
            }

            if (args.ColumnIndex == CrimeTitle.Index)
            {
                var isInvalid = string.IsNullOrWhiteSpace(args.FormattedValue.ToString());
                args.Cancel = isInvalid;
                CrimesDataGrid.Rows[args.RowIndex].ErrorText =
                    isInvalid ? "Crime name cannot be empty" : string.Empty;
                return;
            }
            
            if (args.ColumnIndex == CrimeDescription.Index)
            {
                var isInvalid = string.IsNullOrWhiteSpace(args.FormattedValue.ToString());
                args.Cancel = isInvalid;
                CrimesDataGrid.Rows[args.RowIndex].ErrorText =
                    isInvalid ? "Crime description cannot be empty" : string.Empty;
            }
        };

        CrimesDataGrid.CellValueChanged += async (_, args)
            => await _crimeRepository.Update(_crimes[args.RowIndex]);
        CrimesDataGrid.SelectionChanged += (_, _) =>
        {
            DeleteBtn.Enabled = SelectedCrime is not null;
            OpenCrimeCaseBtn.Enabled = SelectedCrime is not null;
        };
    }

    private async void ManageCrimesForm_Load(object sender, EventArgs e)
    {
        CrimesDataGrid.DataSource = _crimes;
        OpenCrimeCaseBtn.Enabled = false;
        DeleteBtn.Enabled = false;
        await UpdateCrimesList();
        if (!HasEditAccess)
        {
            AddBtn.Enabled = false;
            DeleteBtn.Enabled = false;
            return;
        }

        ConfigureEdit();
    }


    private async void AddBtn_Click(object sender, EventArgs e)
    {
        await _crimeRepository.Add(Crime.New());
        await UpdateCrimesList();
    }

    private async void DeleteBtn_Click(object sender, EventArgs e)
    {
        if (SelectedCrime is null) return;

        await _crimeRepository.Delete(SelectedCrime.IdCrime);
        await UpdateCrimesList();
    }

    private async void OpenCrimeCaseBtn_Click(object sender, EventArgs e)
    {
        if (SelectedCrime is null) return;
        var found = await _criminalCaseRepository.Get(SelectedCrime.IdCrime);
        if (found is null)
        {
            await _criminalCaseRepository.Add(new CriminalCase
            {
                IdCrime = SelectedCrime.IdCrime,
                DateStart = DateTime.Now,
                DateEnd = DateTime.Now
            });
            found = await _criminalCaseRepository.Get(SelectedCrime.IdCrime);
        }

        if (found is null) return;
        var crimeCaseForm = new CriminalCaseForm(SelectedCrime, found);
        crimeCaseForm.Show();
        Enabled = false;
        crimeCaseForm.FormClosed += async (_, _) =>
        {
            Enabled = true;
            await UpdateCrimesList();
        };
    }
}