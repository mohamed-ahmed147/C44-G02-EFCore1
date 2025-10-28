using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EFCoreAssignment01.Models
{
    public class Department
    {
        [Key]
        public int DepartmentId { get; set; }
        [Length(15,5)]
        [Column ( TypeName = "varchar")]
        public string Name { get; set; }
        public int InstructorId { get; set; }
        public DateTime HiringDate { get; set; }
    }
}
