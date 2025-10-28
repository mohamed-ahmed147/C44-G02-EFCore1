using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EFCoreAssignment01.Models
{
    public class Student
    {
        [Key]
        public int StudentId { get; set; }
        [Length(10,5)]
        public string FirstName { get; set; }
        [Length(10,5)]
        public string LastName { get; set; }
        [Range(18,60)]
        public  int Age { get; set; }
        public string Address { get; set; }
        public int DepartmentId { get; set; }
    }
}
