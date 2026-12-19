using DAL;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

public class exam_score
{
    [Key]
    public int exam_score_id { get; set; }
    public int abiturient_id { get; set; }
    public int subject_id { get; set; }
    public int score { get; set; }

    [ForeignKey(nameof(abiturient_id))]
    public virtual abiturient abiturient { get; set; } = null!;

    [ForeignKey(nameof(subject_id))]
    public virtual subject subject { get; set; } = null!;
}