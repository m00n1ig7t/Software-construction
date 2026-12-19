using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace DAL
{
    [Table("speciality")]
    public class speciality
    {
        [Key]
        public int speciality_id { get; set; }
        public string name { get; set; } = "";
        public int plan_places { get; set; }
        public string faculty { get; set; } = "";

        public virtual ICollection<application> applications { get; set; } = new List<application>();
    }
}