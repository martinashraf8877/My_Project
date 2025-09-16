using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Sol.core.Models
{
   public class Department
    {
        [Key]
        public int Dnum { get; set; }

        [Required]
        [StringLength(100)]
        public string Dname { get; set; }

        [Required]
        public DateTime Start_date { get; set; }

        [Required]
        [StringLength(9)]
        public string SSN { get; set; }

        // relation
        public ICollection<Employee> Employees { get; set; } = new List<Employee>();

    }
}
