using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EFCoreAssignment01.Models
{
    public class Course
    {
        public int CourseId { get; set; }

        [DataType(DataType.Duration)]
        public int Duration { get; set; }
        [Length(10,5)]
        [Column(TypeName = "varchar")]
        public string Name { get; set; }
        [Range(18,60)]
        public int Age { get; set; }
        public string Description { get; set; }
        public int TopicId { get; set; }

    }
}
