namespace BLL.DTO
{
    public class FacultyReport
    {
        public string FacultyName { get; set; } = "";
        public List<SpecialityReport> Specialities { get; set; } = new();
    }
}