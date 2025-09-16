using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Sol.core.Models
{
    public class Dependent
    {
        [Key]
        public int Id { get; set; }

        [Required]
        [StringLength(9)]
        public string ESSN { get; set; }

        [Required]
        [StringLength(50)]
        public string Dependent_name { get; set; }

        [Required]
        [StringLength(20)]
        public string Sex { get; set; }

        [Required]
        public string Bdate { get; set; }

        [Required]
        [StringLength(25)]
        public string Relationship { get; set; }

        // relation
        public ICollection<Employee> Employees { get; set; } = new List<Employee>();

    }
}
