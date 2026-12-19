namespace BLL.DTO
{
    public class Abiturient
    {
        public int Id { get; set; }
        public string FullName { get; set; } = "";
        public int Achievement { get; set; }
        public List<Application> Applications { get; set; } = new();
    }
}