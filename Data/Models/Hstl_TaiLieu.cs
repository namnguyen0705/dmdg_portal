using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Data.Models
{
    [Table("Hstl_TaiLieu")]
    public class Hstl_TaiLieu
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int IDTaiLieu { get; set; }

        public string Ma { get; set; }

        public string Ten { get; set; }

        public string KyHieu { get; set; }

        public int? IDLoaiTaiLieu { get; set; }

        public DateTime? NgayBanHanh { get; set; }

        public DateTime? NgayCoHieuLuc { get; set; }

        public int? IDCoQuanBanHanh { get; set; }

        public bool? HieuLuc { get; set; }

        public string TrichYeu { get; set; }

        public string TepDinhKem { get; set; }

        public int? IDThuMuc { get; set; }
    }
}
