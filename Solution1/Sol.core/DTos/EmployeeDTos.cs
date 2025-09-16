using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Sol.core.DTos
{
    public class EmployeeDTos
    {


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


    }
    }


