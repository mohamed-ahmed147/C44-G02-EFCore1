using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EFCoreAssignment01.Models
{
    public class Instructor
    {
        public int InstructorId { get; set; }
        [Length(15,5)]
        [Column(TypeName = "varchar")]
        public string Name { get; set; }

        [DataType(DataType.Currency)]
        public decimal Salary { get; set; }
        public string Address { get; set; }
        public int DepartmentId { get; set; }
        public decimal Bouns { get; set; }
        public decimal HourRate { get; set; }

    }
}
