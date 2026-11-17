using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace DAL
{
    [Table("exam_score")]
    public class exam_score
    {
        [Key]
        public int exam_score_id { get; set; }
        public int abiturient_id { get; set; }
        public int subject_id { get; set; }
        public int score { get; set; }

        public virtual abiturient abiturient { get; set; } = null!;
        public virtual subject subject { get; set; } = null!;
    }
}