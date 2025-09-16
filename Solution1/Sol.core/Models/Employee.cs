using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Sol.core.Models
{
    public class Employee
    {
        [Key]
        public int SSN { get; set; }

        [Required]
        [StringLength(50)]
        public string Fname { get; set; }

        [Required]
        [StringLength(50)]
        public string Lname { get; set; }

        public string Address { get; set; }

        public decimal Salary { get; set; }

        public DateTime HireDate { get; set; }

        // relation
        public ICollection<Projects> Projects { get; set; } = new List<Projects>();
        public ICollection<Dependent> Dependents { get; set; }= new List<Dependent>();
    }
}
