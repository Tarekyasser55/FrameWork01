using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FrameWork01.Models
{
    internal class Topic
    {
        [Key]
        public int topID { get; set; }
        [Required]
        [Column(TypeName ="varchar")]
        [MaxLength(20)]
        public string Name { get; set; } = null!;
    }
}
