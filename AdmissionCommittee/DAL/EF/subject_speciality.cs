using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations.Schema;

namespace DAL
{
    [Table("subject_speciality")]
    [PrimaryKey(nameof(subject_id), nameof(speciality_id))]
    public class subject_speciality
    {
        public int subject_id { get; set; }
        public int speciality_id { get; set; }

        public virtual speciality speciality { get; set; } = null!;
        public virtual subject subject { get; set; } = null!;
    }
}