using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Data.Models
{
    [Table("Svdt_DuLieuCongTrinh")]
    public class Svdt_DuLieuCongTrinh
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int IDDuLieuCongTrinhSVDT { get; set; }

        public string ThongTinChung { get; set; }

        public string ThongTinTaiChinh { get; set; }

        public double? ChiPhiDauTuXayDung { get; set; }

        public int? IDCongTrinh { get; set; }
    }
}
