using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace DAL
{
    [Table("application")]
    public class application
    {
        [Key]
        public int application_id { get; set; }
        public int abiturient_id { get; set; }
        public int speciality_id { get; set; }
        public DateOnly date { get; set; }
        public int priority { get; set; }

        [ForeignKey("abiturient_id")]
        public virtual abiturient abiturient { get; set; } = null!;

        [ForeignKey("speciality_id")]
        public virtual speciality speciality { get; set; } = null!;

        public int? user_id { get; set; }
    }
}