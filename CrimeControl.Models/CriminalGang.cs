namespace CrimeControl.Models {
    public sealed class CriminalGang : DbModel
    {
        public int IdGang { get; set; }
        public string NameGang { get; set; } = string.Empty;
        public string Territory { get; set; } = string.Empty;

        public static CriminalGang New()
        {
            return new CriminalGang
            {
                NameGang = "New gang",
                Territory = "New territory"
            };
        }
    }
}