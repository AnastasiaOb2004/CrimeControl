using System;

namespace CrimeControl.Models {
    [Serializable]
    public sealed class PersonCriminal : DbModel
    {
        public int IdCriminal { get; set; }
        public string FirstName { get; set; } = string.Empty;
        public string LastName { get; set; } = string.Empty;
        public string NickName { get; set; } = string.Empty;
        public int Height { get; set; }
        public string HairColor { get; set; } = string.Empty;
        public string EyeColor { get; set; } = string.Empty;
        public string SpecialInfo { get; set; } = string.Empty;
        public string Citizenship { get; set; } = string.Empty;
        public DateTime BirthDate { get; set; }
        public string BirthPlace { get; set; } = string.Empty;
        public string LastLocation { get; set; } = string.Empty;
        public string Languages { get; set; } = string.Empty;
        public string CriminalProfession { get; set; } = string.Empty;
        public bool IsDead { get; set; }
        public bool IsArchive { get; set; }
        public bool Wanted { get; set; }
        public string PhotoUrl { get; set; }

        public static PersonCriminal New()
        {
            return new PersonCriminal
            {
                FirstName = "UNSET",
                LastName = "UNSET",
                Height = 0,
                EyeColor = "UNSET",
                Citizenship = "UNSET",
                BirthDate = DateTime.Now - TimeSpan.FromDays(365 * 20),
                BirthPlace = "UNSET",
                LastLocation = "UNSET",
                Languages = "UNSET",
                CriminalProfession = "UNSET",
                IsDead = false,
                IsArchive = false,
                Wanted = false,
                PhotoUrl = null
            };
        }
    }
}