using CrimeControl.Models;
namespace CrimeControl.Models {

    public sealed class AppUser: DbModel
    {
        public int AppUserId { get; set; }
        public string Login { get; set; } = string.Empty;
        public string Password { get; set; } = string.Empty;
        public bool IsAdmin { get; set; }
    
        public static AppUser New()
        {
            return new AppUser
            {
                Login = "New user",
                Password = "New password",
                IsAdmin = false
            };
        }
    }
}