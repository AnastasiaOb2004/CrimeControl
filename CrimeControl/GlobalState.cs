using CrimeControl.Models;

namespace CrimeControl;

public static class GlobalState
{
    public static AppUser? CurrentUser { get; set; }
    public static bool IsAdmin => CurrentUser?.IsAdmin ?? false;
}