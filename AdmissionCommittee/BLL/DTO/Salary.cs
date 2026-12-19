namespace BLL.DTO
{
    public class Salary
    {
        public string JobTitle { get; set; } = "";
        public int Hours { get; set; }
        public int Rate { get; set; }
        public double TotalSalary => Hours * Rate;
    }
}