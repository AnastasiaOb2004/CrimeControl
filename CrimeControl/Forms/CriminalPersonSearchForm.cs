using System.Diagnostics;
using CrimeControl.Models;
using CrimeControl.Repository;

namespace CrimeControl.Forms;

public partial class CriminalPersonSearchForm : Form
{
    private readonly PersonCriminalRepository _crimeRepository = PersonCriminalRepository.Instance;
    public CriminalPersonSearchForm() => InitializeComponent();
    public event EventHandler<List<PersonCriminal>>? PersonSelected;


    private void UpdateButtons(object _, EventArgs e)
    {
        birthDateSearchPicker.Enabled = enableBirthDateSearch.Checked;
        birthPlaceSearchText.Enabled = enableBirthPlaceSearch.Checked;
        wantedSelectSearch.Enabled = enableWantedSearch.Checked;
        lnameSearchText.Enabled = enableLNameSearch.Checked;
        crimeParticipantSelectSearch.Enabled = enableCrimeParticipantSearch.Checked;
        nameSearchText.Enabled = enableNameSearch.Checked;
    }

    private void CriminalPersonSearch_Load(object sender, EventArgs e)
    {
        returnSelectedBtn.Enabled = false;
        nameSearchText.Enabled = enableNameSearch.Checked;
        lnameSearchText.Enabled = enableLNameSearch.Checked;
        crimeParticipantSelectSearch.Enabled = enableCrimeParticipantSearch.Checked;
        wantedSelectSearch.Enabled = enableWantedSearch.Checked;
        birthPlaceSearchText.Enabled = enableBirthPlaceSearch.Checked;
        birthDateSearchPicker.Enabled = enableBirthDateSearch.Checked;

        crimeParticipantSelectSearch.SelectedIndex = 0;
        wantedSelectSearch.SelectedIndex = 0;
        FoundPersonTable.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
        FoundPersonTable.MultiSelect = false;

        FoundPersonTable.SelectionChanged +=
            (_, _) => returnSelectedBtn.Enabled = FoundPersonTable.SelectedRows.Count > 0;
    }

    private async void searchBtn_Click(object sender, EventArgs e)
    {
        var nameParam = new PersonCriminalRepository.SearchParam<string>(enableNameSearch.Checked, nameSearchText.Text);
        var lnameParam =
            new PersonCriminalRepository.SearchParam<string>(enableLNameSearch.Checked, lnameSearchText.Text);
        var crimeParticipantParam = new PersonCriminalRepository.SearchParam<bool>(enableCrimeParticipantSearch.Checked,
            crimeParticipantSelectSearch.SelectedIndex == 1);
        var wantedParam =
            new PersonCriminalRepository.SearchParam<bool>(enableWantedSearch.Checked,
                wantedSelectSearch.SelectedIndex == 1);
        var birthPlaceParam =
            new PersonCriminalRepository.SearchParam<string>(enableBirthPlaceSearch.Checked, birthPlaceSearchText.Text);
        var birthDateParam =
            new PersonCriminalRepository.SearchParam<DateTime>(enableBirthDateSearch.Checked,
                birthDateSearchPicker.Value);

        var result = await _crimeRepository.Search(nameParam, lnameParam, crimeParticipantParam, wantedParam,
            birthPlaceParam,
            birthDateParam);

        FoundPersonTable.DataSource = result;

        if (FoundPersonTable.Rows.Count > 0)
        {
            FoundPersonTable.Rows[0].Selected = true;
        }
    }

    private void returnSelectedBtn_Click(object sender, EventArgs e)
    {
        var selectedPerson = (PersonCriminal)FoundPersonTable.SelectedRows[0].DataBoundItem;
        PersonSelected?.Invoke(this, new List<PersonCriminal> { selectedPerson });
        Close();
    }

    private void returnFoundBtn_Click(object sender, EventArgs e)
    {
        var allPersons = FoundPersonTable.Rows.Cast<DataGridViewRow>().Select(row => (PersonCriminal)row.DataBoundItem)
            .ToList();

        PersonSelected?.Invoke(this, allPersons);

        Close();
    }

    private void CriminalPersonSearchForm_KeyDown(object sender, KeyEventArgs e)
    {
        Debug.WriteLine(e.KeyCode);
        switch (e.KeyCode)
        {
            case Keys.Escape:
                e.Handled = true;
                Close();
                break;
            case Keys.Enter:
                e.Handled = true;
                searchBtn_Click(sender, e);
                break;
            default:
                return;
        }
    }
}