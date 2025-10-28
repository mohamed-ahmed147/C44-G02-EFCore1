using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EFCoreAssignment01.Models
{
    [PrimaryKey(nameof(CourseId), nameof(InstructorId))]
    public class Course_Instructor
    {
        
        public int InstructorId { get; set; }
        public int CourseId { get;  set; }
        public int Evaluate { get; set; }
 
    }
}
