using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.Identity.Client;

namespace FrameWork01.Models
{
    internal class Department
    {
        [Key]
        public int DEID { set; get; }
        [Required]
        [Column(TypeName="varchar")]
        public string Name { set; get; } = null!;
        public int Ins_ID { set; get; }
        public DateTime HiringDate { set; get; }
public ICollection<Instructor> instructors { set; get; }

    }
}
