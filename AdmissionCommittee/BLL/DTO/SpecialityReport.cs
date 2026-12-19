namespace BLL.DTO
{
    public class SpecialityReport
    {
        public string SpecialityName { get; set; } = "";
        public int PlanPlaces { get; set; }
        public List<CompetitionItem> Abiturients { get; set; } = new();
    }
}