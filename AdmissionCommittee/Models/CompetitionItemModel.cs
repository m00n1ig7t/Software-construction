namespace AdmissionCommittee.Models
{
    public class CompetitionItemModel
    {
        public int Place { get; set; }
        public string FullName { get; set; } = "";
        public int TotalScore { get; set; }
        public int Priority { get; set; } 
        public string Status { get; set; } = ""; 
    }
}