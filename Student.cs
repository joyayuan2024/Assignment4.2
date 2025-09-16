using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Assignment4._2
{
    public class Student
    {
        public int StudentId { get; set; }
        public string StudentName { get; set; }
        public double GPA { get; set; }

        // Optional extra property
        public string Major { get; set; }

        public override string ToString()
        {
            return $"{StudentId} - {StudentName} - GPA: {GPA}";
        }
    }
}
