using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FrameWork01.Models
{
    internal class Course_Inst
    {
    public int inst_ID { set; get; }
  public int Course_ID { set; get; }
 public string evaluate { set; get; }
        public Instructor instructor { set; get; }
        public Course course { set; get; }
    }
}
