using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FrameWork01.Models
{
    internal class Student
    {
        public int Id { set; get; }
        public string FName { set; get; } = null!;
        public string LName { set; get; } = null!;
        [Required]
        [MaxLength(11)]
        public string Address { set; get; }
        [NotMapped]
        public int Age { set; get; }
        public Department D_id { set; get; }
        public ICollection< Stud_Course> Stud_Course { set; get; }
    }
}
