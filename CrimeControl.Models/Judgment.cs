using System;

namespace CrimeControl.Models {
    public class Judgment: DbModel
    {
        public int IdJudgment { get; set; }
        public int IdPersonCriminal { get; set; }
        public DateTime SentencedTo { get; set; }
        public int IdCrime { get; set; }
    }
}