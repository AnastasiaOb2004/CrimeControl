using System.ComponentModel;
using CrimeControl.Models;
using CrimeControl.Repository;
using CrimeControl.UiModels;

namespace CrimeControl.Forms;

public partial class CriminalCaseForm : Form {
    private readonly CriminalCaseRepository _criminalCaseRepository = new(Program.Configuration);
    private readonly CriminalCaseParticipantRepository _criminalCaseParticipantRepository = new(Program.Configuration);
    private readonly JudgmentRepository _judgmentRepository = new(Program.Configuration);

    private readonly Crime _crime;
    private readonly CriminalCase _criminalCase;
    private readonly BindingList<PersonCriminalCaseParticipant> _participants = new();

    private static bool HasEditAccess => GlobalState.IsAdmin;

    private PersonCriminalCaseParticipant? SelectedParticipant => CrimeParticipantsGrid.SelectedRows.Count == 1
        ? CrimeParticipantsGrid.SelectedRows[0].DataBoundItem as PersonCriminalCaseParticipant
        : null;

    public CriminalCaseForm(Crime crime, CriminalCase criminalCase) {
        _crime = crime;
        _criminalCase = criminalCase;
        InitializeComponent();
    }


    private void UpdateButtons() {
        caseStatusSelector.Enabled = HasEditAccess;
        addParticipantBtn.Enabled = _criminalCase.Status == 1 && HasEditAccess;
        deleteParticipantBtn.Enabled = _criminalCase.Status == 1 && HasEditAccess;
        changeParticipantStatusBtn.Enabled = _criminalCase.Status == 1 && HasEditAccess;

        groupCaseStart.Enabled = _criminalCase.Status > 0 && HasEditAccess;
        groupCaseEnd.Enabled = _criminalCase.Status > 1 && HasEditAccess;
        judgeBtn.Enabled = _criminalCase.Status == 2 && HasEditAccess;
    }

    private async Task UpdateParticipantsList() {
        var dbParticipants =
            await _criminalCaseParticipantRepository.GetPersonCriminalCaseParticipants(_criminalCase.IdCrime);
        _participants.Clear();
        foreach (var participant in dbParticipants) {
            _participants.Add(participant);
        }
    }

    private async void CriminalCaseForm_Load(object sender, EventArgs e) {
        CrimeParticipantsGrid.DataSource = _participants;
        Text = $@"Criminal case for crime: {_crime.CrimeTitle}";

        DateStartPicker.Value = _criminalCase.DateStart ?? DateTime.Now;
        DateEndPicker.Value = _criminalCase.DateEnd ?? DateTime.Now;
        caseStatusSelector.SelectedIndex = _criminalCase.Status;

        CrimeParticipantsGrid.SelectionChanged += (_, _) => UpdateButtons();
        UpdateValues();
        await UpdateParticipantsList();
        UpdateButtons();
    }


    private bool TryValidate() {
        if (DateStartPicker.Value < _crime.CrimeDate) {
            MessageBox.Show(@"Date start must be greater than crime date", @"Error", MessageBoxButtons.OK,
                MessageBoxIcon.Error);
            return false;
        }

        if (DateStartPicker.Value <= DateEndPicker.Value) return true;

        MessageBox.Show(@"Date start must be less than date end", @"Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
        return false;
    }

    private void DateStartTimePicker_ValueChanged(object sender, EventArgs e) {
        UpdateValues();
    }

    private void DateStartTimePicker_Validating(object sender, CancelEventArgs e) {
        if (!TryValidate()) e.Cancel = true;
    }

    private async void UpdateValues() {
        if (caseStatusSelector.SelectedIndex is < 0 or > 2) return;
        _criminalCase.Status = caseStatusSelector.SelectedIndex;
        _criminalCase.DateStart = _criminalCase.Status < 1 ? null : DateStartPicker.Value;
        _criminalCase.DateEnd = _criminalCase.Status < 2 ? null : DateEndPicker.Value;

        await _criminalCaseRepository.Update(_criminalCase);
        UpdateButtons();
    }

    private void caseStatusSelector_SelectedIndexChanged(object sender, EventArgs e) {
        UpdateValues();
    }

    private void DateEndPicker_ValueChanged(object sender, EventArgs e) {
        UpdateValues();
    }

    private void DateEndPicker_Validating(object sender, CancelEventArgs e) {
        if (!TryValidate()) e.Cancel = true;
    }

    private void addParticipantBtn_Click(object sender, EventArgs e) {
        var form = new CriminalPersonSearchForm();
        form.PersonSelected += async (_, criminals) => {
            foreach (var person in criminals) {
                var found = await _criminalCaseParticipantRepository.FindByPerson(person.IdCriminal);
                if (found.Any(x => x.Status == false)) {
                    MessageBox.Show(@$"Person {found[0].IdPersonCriminal} already has a criminal case as a Accused",
                        @"Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                if (found.Any(x => x.IdCrime == _criminalCase.IdCrime)) {
                    MessageBox.Show(@$"Person {found[0].IdPersonCriminal} already in this criminal case",
                        @"Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }
            }

            foreach (var person in criminals) {
                var participant = new CriminalCaseParticipant { IdCrime = _criminalCase.IdCrime, IdPersonCriminal = person.IdCriminal, Status = false };
                await _criminalCaseParticipantRepository.Add(participant);
            }

            await UpdateParticipantsList();
        };
        form.Show();
        Enabled = false;
        form.FormClosed += (_, _) => Enabled = true;
    }

    private async void deleteParticipantBtn_Click(object sender, EventArgs e) {
        if (SelectedParticipant is null) return;

        await _criminalCaseParticipantRepository.Delete(SelectedParticipant.IdPersonCriminal,
            SelectedParticipant.IdCrime);
        await UpdateParticipantsList();
    }

    private async void changeParticipantStatusBtn_Click(object sender, EventArgs e) {
        if (SelectedParticipant is null) return;
        SelectedParticipant.Status = !SelectedParticipant.Status;
        await _criminalCaseParticipantRepository.Update(SelectedParticipant);
        await UpdateParticipantsList();
    }

    private async void judgeBtn_Click(object sender, EventArgs e) {
        var currentStatus = _criminalCase.Status;
        if (currentStatus != 2) {
            MessageBox.Show(@"Criminal case must be finished to judge", @"Error", MessageBoxButtons.OK,
                MessageBoxIcon.Error);
            return;
        }

        var judgableParticipants = _participants
            .Where(participant => participant.Status == false)
            .ToList();

        if (judgableParticipants.Count == 0) {
            MessageBox.Show(@"Criminal case must have at least one accused", @"Error", MessageBoxButtons.OK,
                MessageBoxIcon.Error);
            return;
        }

        var tasks = judgableParticipants
            .Select(p => _judgmentRepository.FindByPerson(p.IdPersonCriminal))
            .ToList();

        var results = await Task.WhenAll(tasks);

        for (int i = 0; i < results.Length; i++) {
            var judgments = results[i];
            var participant = judgableParticipants[i];

            if (judgments.Any(x => x.SentencedTo > DateTime.Now)) {
                MessageBox.Show(
                    $@"Person {participant.IdPersonCriminal} already has a judgment that is not expired.",
                    @"Error");
                return;
            }
        }

        var form = new JudgmentForm(judgableParticipants);

        form.Show();
        Enabled = false;
        form.FormClosed += async (_, _) => {
            Enabled = true;
            await UpdateParticipantsList();
        };
    }
}