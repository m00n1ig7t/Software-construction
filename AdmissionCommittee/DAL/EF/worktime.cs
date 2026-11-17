using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace DAL
{
    [Table("worktime")]
    public class worktime
    {
        [Key]
        public int id { get; set; }
        public int user_id { get; set; }
        public int job_title_id { get; set; }
        public DateTime time_in { get; set; }
        public DateTime? time_out { get; set; }
    }
}