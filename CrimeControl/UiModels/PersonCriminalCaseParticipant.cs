using CrimeControl.Models;
using CrimeControl.Repository;

namespace CrimeControl.UiModels;

public class PersonCriminalCaseParticipant: CriminalCaseParticipant
{
    public string FullName { get; set; } = string.Empty;
    public string StatusName { get; set; } = string.Empty;
    public DateTime? SentencedTo { get; set; }
}