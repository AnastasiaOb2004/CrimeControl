namespace CrimeControl.Models {
    public class CriminalCaseParticipant : DbModel
    {
        public int IdPersonCriminal { get; set; }
        public int IdCrime { get; set; }
        public bool Status { get; set; }
    }
}