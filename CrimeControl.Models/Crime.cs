using System;

namespace CrimeControl.Models {
    public class Crime: DbModel
    {
        public int IdCrime { get; set; }
        public string CrimeTitle { get; set; } = string.Empty;
        public string CrimeDescription { get; set; } = string.Empty;
        public DateTime CrimeDate { get; set; } = DateTime.Now;

        public static Crime New()
        {
            return new Crime
            {
                CrimeTitle = "New crime",
                CrimeDate = DateTime.Now,
                CrimeDescription = "New crime description"
            };
        }
    }
}