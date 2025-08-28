using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Azure;
namespace FrameWork01.Models
{
    [Table("courses")]
    internal class Course
    {
        [Key]
      public int ID { set; get; }
 public DateTime Duration { get; set; }
        public string Name { set; get; } = null!;
  public string Description { set; get; }
   public int Top_ID { set; get; }
    }
}
