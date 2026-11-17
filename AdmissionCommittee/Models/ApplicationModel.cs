namespace AdmissionCommittee.Models
{
    public class ApplicationModel
    {
        public int AppId { get; set; }
        public int AbiturientId { get; set; }
        public string FullName { get; set; } = "";
        public string Speciality { get; set; } = "";
        public int Score { get; set; }
        public int SpecialityId { get; set; }
        public int Achievement { get; set; }
        public int Priority { get; set; }
    }
}