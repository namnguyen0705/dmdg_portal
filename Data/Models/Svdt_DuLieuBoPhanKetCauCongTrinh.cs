using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Data.Models
{
    [Table("Svdt_DuLieuBoPhanKetCauCongTrinh")]
    public class Svdt_DuLieuBoPhanKetCauCongTrinh
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int IDDuLieuBoPhanKetCauCongTrinh { get; set; }

        public string ThongTinChung { get; set; }

        public string ThongTinKinhTeTaiChinh { get; set; }

        public int? IDCapCongTrinh { get; set; }

        public double? ChiPhiDauTuXayDung { get; set; }
    }
}
