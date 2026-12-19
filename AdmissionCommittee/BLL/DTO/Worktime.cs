namespace BLL.DTO
{
    public class Worktime
    {
        public int Id { get; set; }
        public DateTime Date { get; set; }
        public TimeSpan TimeIn { get; set; }
        public TimeSpan? TimeOut { get; set; }
        public int JobTitleId { get; set; }

    }
}