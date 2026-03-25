using System.ComponentModel;
using CrimeControl.Models;
using CrimeControl.Repository;
using CrimeControl.UiModels;

namespace CrimeControl.Forms;

public partial class ManageCriminalGangsForm : Form
{
    private readonly CriminalGangRepository _criminalGangRepository = new(Program.Configuration);
    private readonly GangMemberRepository _gangMemberRepository = new(Program.Configuration);
    private static bool HasEditAccess => GlobalState.IsAdmin;

    private CriminalGang? SelectedCriminalGang => GangsGrid.SelectedRows.Count != 1
        ? null
        : GangsGrid.SelectedRows[0].DataBoundItem as CriminalGang;

    private PersonGangMember? SelectedGangMember => GangMembersGrid.SelectedRows.Count != 1
        ? null
        : GangMembersGrid.SelectedRows[0].DataBoundItem as PersonGangMember;


    private readonly BindingList<CriminalGang> _criminalGangs = new();
    private readonly BindingList<PersonGangMember> _gangMembers = new();
    public ManageCriminalGangsForm() => InitializeComponent();

    private void ConfigureGrids()
    {
        GangsGrid.DataSource = _criminalGangs;
        GangMembersGrid.DataSource = _gangMembers;

        if (!HasEditAccess)
        {
            AddBtn.Enabled = false;
            DeleteBtn.Enabled = false;

            foreach (DataGridViewColumn column in GangsGrid.Columns)
                column.ReadOnly = true;
        }

        GangsGrid.SelectionChanged += (_, _) => SelectedGangChanged();
        GangMembersGrid.SelectionChanged += (_, _) => SelectedGangMemberChanged();
    }


    private async Task UpdateCriminalGangsList()
    {
        _criminalGangs.Clear();
        foreach (var gang in await _criminalGangRepository.GetAll())
            _criminalGangs.Add(gang);
        TitleLabel.Text = $@"Manage criminal gangs ({_criminalGangs.Count})";
    }

    private async void SelectedGangChanged()
    {
        _gangMembers.Clear();
        DeleteBtn.Enabled = SelectedCriminalGang is not null && HasEditAccess;
        membersPanel.Enabled = SelectedCriminalGang is not null && HasEditAccess;
        if (SelectedCriminalGang is null) return;
        var gangMembers = await _gangMemberRepository.GetOfGang(SelectedCriminalGang.IdGang);
        foreach (var gangMember in gangMembers)
            _gangMembers.Add(gangMember);
    }

    private bool _isUpdatingSelectedGangMember;

    private void SelectedGangMemberChanged()
    {
        _isUpdatingSelectedGangMember = true;
        deleteInGangMemberBtn.Enabled = SelectedGangMember is not null && HasEditAccess;
        SelectedGangMemberPanel.Enabled = SelectedGangMember is not null && HasEditAccess;

        if (SelectedGangMember is null) return;

        if (SelectedGangMember.DateExit.HasValue)
        {
            enableLeavedCheck.Checked = true;
            leavedDateSelector.Value = SelectedGangMember.DateExit.Value;
        }
        else
        {
            enableLeavedCheck.Checked = false;
        }

        TitleInGangInput.Text = SelectedGangMember.PersonTitle;
        enteredToGangDate.Value = SelectedGangMember.DateEnter;
        _isUpdatingSelectedGangMember = false;
    }

    private void ConfigureEdit()
    {
        GangsGrid.CellValidating += (_, args) =>
        {
            if (args.ColumnIndex != 1) return;
            var isInvalid = string.IsNullOrWhiteSpace(args.FormattedValue.ToString());
            args.Cancel = isInvalid;
            GangsGrid.Rows[args.RowIndex].ErrorText =
                isInvalid ? "Crime gang name cannot be empty" : string.Empty;
        };

        GangsGrid.CellValueChanged += async (_, args)
            => await _criminalGangRepository.Update(_criminalGangs[args.RowIndex]);
        SelectedGangChanged();
    }

    private async void ManageCrimesForm_Load(object sender, EventArgs e)
    {
        await UpdateCriminalGangsList();
        ConfigureGrids();
        SelectedGangMemberChanged();
        if (HasEditAccess)
        {
            ConfigureEdit();
        }
    }


    private async void AddBtn_Click(object sender, EventArgs e)
    {
        await _criminalGangRepository.Add(CriminalGang.New());
        await UpdateCriminalGangsList();
    }

    private async void DeleteBtn_Click(object sender, EventArgs e)
    {
        if (GangsGrid.SelectedRows.Count != 1) return;
        var selectedCriminalGang = _criminalGangs[GangsGrid.SelectedRows[0].Index];
        await _criminalGangRepository.Delete(selectedCriminalGang.IdGang);
        await UpdateCriminalGangsList();
    }

    private void addMembersBtn_Click(object sender, EventArgs e)
    {
        if (SelectedCriminalGang is null) return;
        var searchForm = new CriminalPersonSearchForm();
        searchForm.PersonSelected += async (_, personList) =>
        {
            var thisGangMembers = await _gangMemberRepository.GetOfGang(SelectedCriminalGang.IdGang);
            var personAlreadyInGang = personList.Any(person =>
                thisGangMembers.Any(gangMember => gangMember.IdCriminal == person.IdCriminal));
            if (personAlreadyInGang)
            {
                MessageBox.Show(@"Selected Person is already in this gang", @"Error", MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
                return;
            }

            foreach (var person in personList)
            {
                var otherGangMembers = await _gangMemberRepository.GetAllOfPerson(person.IdCriminal);
                if (!otherGangMembers.Any(gangMember => gangMember.DateExit is null)) continue;
                MessageBox.Show(@"Selected Person is already in other gang", @"Error", MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
                return;
            }

            foreach (var gangMember in personList.Select(person => new GangMember
                     {
                         IdCriminal = person.IdCriminal,
                         IdGang = SelectedCriminalGang.IdGang,
                         DateEnter = DateTime.Now,
                         PersonTitle = string.Empty,
                         DateExit = null
                     }))
            {
                await _gangMemberRepository.Add(gangMember);
            }

            SelectedGangChanged();
        };


        searchForm.Show();
        Enabled = false;
        searchForm.FormClosed += (_, _) => Enabled = true;
    }


    private async void UpdateSelectedGangMember(object _, EventArgs e) //Called by ui
    {
        if (_isUpdatingSelectedGangMember) return;
        if (SelectedGangMember is null) return;
        leavedDateSelector.Enabled = enableLeavedCheck.Checked;
        SelectedGangMember.DateExit = enableLeavedCheck.Checked ? leavedDateSelector.Value : null;
        SelectedGangMember.DateEnter = enteredToGangDate.Value;
        SelectedGangMember.PersonTitle = TitleInGangInput.Text;
        await _gangMemberRepository.Update(SelectedGangMember);
        GangMembersGrid.Refresh();
    }


    private async void deleteInGangMemberBtn_Click(object sender, EventArgs e)
    {
        if (SelectedGangMember is null) return;
        await _gangMemberRepository.Delete(SelectedGangMember.IdCriminal, SelectedGangMember.IdGang);
        _gangMembers.Remove(SelectedGangMember);
    }

    private void TitleInGangInput_Validating(object sender, CancelEventArgs e)
    {
        if (string.IsNullOrEmpty(TitleInGangInput.Text)) return;
        var isInvalid = TitleInGangInput.Text.All(char.IsDigit);
        e.Cancel = isInvalid;
        if (isInvalid)
            MessageBox.Show(@"Title cannot contain only numbers", @"Error", MessageBoxButtons.OK,
                MessageBoxIcon.Error);
    }
}