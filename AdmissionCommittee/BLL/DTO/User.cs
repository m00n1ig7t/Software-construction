namespace BLL.DTO
{
    public class User
    {
        public int id { get; set; }
        public string first_name { get; set; } = "";
        public string last_name { get; set; } = "";
        public string? middle_name { get; set; }
        public string FullName => $"{last_name} {first_name} {middle_name}";
    }
}