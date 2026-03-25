using CrimeControl.Models;

namespace CrimeControl.UiModels;

public class PersonGangMember: GangMember
{
    public string FullName { get; set; } = string.Empty;
}