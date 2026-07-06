using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Data.Models
{
    [Table("Csg_DuLieuCongTrinh")]
    public class Csg_DuLieuCongTrinh
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int IDDuLieuCongTrinhCSGXD { get; set; }

        public string ThongTinChung { get; set; }

        public string ThongTinTaiChinh { get; set; }

        public double? ChiPhiDauTuXayDung { get; set; }

        public double? ChiPhiThietBi { get; set; }

        public double? ChiPhiKhac { get; set; }

        public int IDCongTrinh { get; set; }
    }
}
