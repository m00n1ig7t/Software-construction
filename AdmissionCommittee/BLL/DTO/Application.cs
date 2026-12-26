namespace BLL.DTO
{
    public class Application
    {
        public int AppId { get; set; }
        public int AbiturientId { get; set; }
        public string FullName { get; set; } = "";
        public string Speciality { get; set; } = "";
        public int SpecialityId { get; set; }
        public int Score { get; set; }
        public int Achievement { get; set; }
        public int Priority { get; set; }
        public string Faculty { get; set; } = "";
        public string Status { get; set; } = "";
        public string Subjects { get; set; } = "";
        public int? UserId { get; set; }
        public string UserName { get; set; } = "";
        public DateOnly Date { get; set; }
    }
}