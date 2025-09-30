using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.VisualBasic;

namespace FrameWork01.Models
{
    internal class Instructor
    {
        public int ID { set; get; }
        public string Name { set; get; } = null!;
        public double Bouns { set; get; }
        public decimal Salary { set; get; }
        public string? Adress { set; get; }
        public DateTime HourRate { set; get; } 
        public int Dept_ID { set; get; }
        public ICollection<Course_Inst> course_Insts { set; get; }
    }
}
