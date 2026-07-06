using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Data.Models
{
    [Table("Csg_NhanCongCongTrinh")]
    public class Csg_NhanCongCongTrinh
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int IDNhanCongCongTrinh { get; set; }

        public int? IDDuLieuCongTrinhCSGXD { get; set; }

        public int? IDNhanCong { get; set; }

        public string ThoiDiemTinh { get; set; }

        public double? Gia { get; set; }
    }
}
