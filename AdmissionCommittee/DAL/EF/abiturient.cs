using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace DAL
{
    [Table("abiturient")]
    public class abiturient
    {
        [Key]
        public int abiturient_id { get; set; }
        public string first_name { get; set; } = "";
        public string last_name { get; set; } = "";
        public string? middle_name { get; set; }
        public int achievement { get; set; }

        public virtual ICollection<application> applications { get; set; } = new List<application>();
        public virtual ICollection<exam_score> exam_scores { get; set; } = new List<exam_score>();
    }
}