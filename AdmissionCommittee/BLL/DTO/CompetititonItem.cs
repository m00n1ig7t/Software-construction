namespace BLL.DTO
{
    public class CompetitionItem
    {
        public int ApplicationId { get; set; }
        public int AbiturientId { get; set; }
        public int SpecialityId { get; set; }
        public int Place { get; set; }
        public string FullName { get; set; } = "";
        public int TotalScore { get; set; }
        public int Priority { get; set; }
        public string Status { get; set; } = "";
    }
}