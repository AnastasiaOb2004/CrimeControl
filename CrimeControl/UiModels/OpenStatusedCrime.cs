using CrimeControl.Models;

namespace CrimeControl.UiModels;

public class OpenStatusedCrime: Crime
{
    public bool HasCriminalCase { get; set; }
}