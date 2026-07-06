using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Data.Models
{
    [Table("Bg_BangGiaThayThe")]
    public class Bg_BangGiaThayThe
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int Id { get; set; }
        public int IdBangGia { get; set; }
        public int IdBangGiaThayThe { get; set; }
        public int? IdLoaiThayThe { get; set; }
    }
}
