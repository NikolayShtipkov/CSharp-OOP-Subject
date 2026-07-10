using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Excercise
{
    public class Student
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public char Class { get; set; }
        public double OverallGrade { get; set; }
        public Teacher[] Teachers { get; set; }
    }
}
