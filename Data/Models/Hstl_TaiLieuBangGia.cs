using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Data.Models
{
    [Table("Hstl_TaiLieuBangGia")]
    public class Hstl_TaiLieuBangGia
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int IDTaiLieuBangGia { get; set; }

        public int IDBangGia { get; set; }

        public int IDTaiLieu { get; set; }
    }
}
