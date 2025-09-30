using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FrameWork01.Models
{
    internal class Stud_Course
    {
        public int stud_ID { set; get; }
        public int Course_ID { set; get; }
        public int Grade { set; get; }
        public Student student { set; get; }
        public Course course { set; get }
    }
}
