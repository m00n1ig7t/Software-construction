using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace DAL
{
    [Table("subject")]
    public class subject
    {
        [Key]
        public int subject_id { get; set; }
        public string name { get; set; } = "";

        public virtual ICollection<exam_score> exam_scores { get; set; } = new List<exam_score>();
    }
}