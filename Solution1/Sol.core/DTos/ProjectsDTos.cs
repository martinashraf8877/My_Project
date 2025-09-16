using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Sol.core.DTos
{
    public class ProjectsDTos
    {
        public int Pnumber { get; set; }

        [Required]
        [StringLength(100)]
        public string Pname { get; set; }

        [Required]
        public string Plocation { get; set; }
    }
}
