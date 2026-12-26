using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace DAL
{
    [Table("job_title")]
    public class job_title
    {
        [Key]
        public int id { get; set; }
        public string name { get; set; } = "";
        public int rate { get; set; }
        public string? icon { get; set; }
    }
}