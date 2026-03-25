using System;

namespace CrimeControl.Models {
    [Serializable]
    public sealed class CriminalCase : DbModel
    {
        public int IdCrime { get; set; }
        public DateTime? DateStart { get; set; } = DateTime.Now;
        public DateTime? DateEnd { get; set; } = DateTime.Now;
        public int Status { get; set; }
    }
}