namespace BLL.DTO
{
    public class ReportRow
    {
        public string FullName { get; set; } = "";
        public List<Salary> Jobs { get; set; } = new();
        public int TotalHours => Jobs.Sum(j => j.Hours);
        public double TotalSalary => Jobs.Sum(j => j.TotalSalary);
    }
}