using System.ComponentModel;
using CrimeControl.Models;
using CrimeControl.Repository;
using CrimeControl.UiModels;

namespace CrimeControl.Forms;

public partial class JudgmentForm : Form
{
    private readonly JudgmentRepository _judgmentRepository = new(Program.Configuration);
    public JudgmentForm(IList<PersonCriminalCaseParticipant> judgableParticipants)
    {
        _participants = new BindingList<PersonCriminalCaseParticipant>(judgableParticipants);
        InitializeComponent();
    }

    private readonly BindingList<PersonCriminalCaseParticipant> _participants;

    private PersonCriminalCaseParticipant? SelectedParticipant
    {
        get
        {
            if (CrimeParticipantsGrid.SelectedRows.Count == 0)
                return null;
            return (PersonCriminalCaseParticipant)CrimeParticipantsGrid.SelectedRows[0].DataBoundItem;
        }
    }


    private void SelectionChanged()
    {
        DateSentencedPicker.Enabled = SelectedParticipant is not null;
        if (SelectedParticipant == null)
        {
            SelectedLabel.Text = "";
            return;
        }

        SelectedLabel.Text = $@"{SelectedParticipant.FullName}";
        DateSentencedPicker.Value = SelectedParticipant.SentencedTo ?? DateTime.Now + TimeSpan.FromDays(1);
    }

    private void ConfigureParticipantsGrid()
    {
        CrimeParticipantsGrid.DataSource = _participants;
        CrimeParticipantsGrid.SelectionChanged += (_, _) => SelectionChanged();
    }

    private void JudgmentForm_Load(object sender, EventArgs e)
    {
        ConfigureParticipantsGrid();
        SelectionChanged();
    }

    private void DateSentencedPicker_ValueChanged(object sender, EventArgs e)
    {
        if (SelectedParticipant == null)
        {
            return;
        }

        if (SelectedParticipant.SentencedTo == DateSentencedPicker.Value)
        {
            return;
        }

        SelectedParticipant.SentencedTo = DateSentencedPicker.Value;
        CrimeParticipantsGrid.Refresh();
    }

    private void DateSentencedPicker_Validating(object sender, CancelEventArgs e)
    {
        if (SelectedParticipant == null)
            return;

        if (DateSentencedPicker.Value > DateTime.Now) return;

        MessageBox.Show(@"SentencedTo date cannot be less than DateStart", @"Error", MessageBoxButtons.OK,
            MessageBoxIcon.Error);
        DateSentencedPicker.Value = SelectedParticipant.SentencedTo ?? DateTime.Now;
        e.Cancel = true;
    }

    private async void judgeBtb_Click(object sender, EventArgs e)
    {
        foreach (var participant in _participants)
        {
            if (participant.SentencedTo == null)
            {
                MessageBox.Show(@"All participants must have SentencedTo date", @"Error", MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
                return;
            }
        }
        
        foreach (var participant in _participants)
        {
            await _judgmentRepository.Add(new Judgment
            {
                IdPersonCriminal = participant.IdPersonCriminal,
                IdCrime = participant.IdCrime,
                SentencedTo = participant.SentencedTo!.Value
            });
        }
        Close();
    }
}