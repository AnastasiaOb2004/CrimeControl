using System;

namespace CrimeControl.Models {
    [Serializable]
    public class GangMember : DbModel
    {
        public int IdGang { get; set; }
        public int IdCriminal { get; set; }
        public DateTime DateEnter { get; set; }
        public DateTime? DateExit { get; set; }
        public string PersonTitle { get; set; }
    
    }
}