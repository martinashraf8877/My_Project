using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Sol.core.Models
{
    public class Projects
    {
        [Key]
        public int Pnumber { get; set; }

        [Required]
        [StringLength(100)]
        public string Pname { get; set; }

        [Required]
        public string Plocation { get; set; }


        //relation
        public ICollection<Department> Departments { get; set; } = new List<Department>();

    }
}
