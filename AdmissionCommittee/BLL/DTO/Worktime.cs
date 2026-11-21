namespace BLL.DTO
{
    public class Worktime
    {
        public int Id { get; set; }
        public DateTime Date { get; set; }
        public TimeSpan TimeIn { get; set; }
        public TimeSpan? TimeOut { get; set; }

        public int JobTitleId { get; set; }
        public string JobTitleName { get; set; } = "";


        public class Salary
        {
            public string JobTitle { get; set; } = "";
            public int Hours { get; set; }
            public decimal SalarySum { get; set; }
        }
    }
}