using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Data.Models
{
    [Table("Dm_DinhMuc")]
    public class Dm_DinhMuc
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int IDDinhMuc { get; set; }

        public string Ma { get; set; }

        public string Ten { get; set; }
        public int? IDTinh { set; get; }
        public int? IDTinhCu { set; get; }

        public int? IDNhomDinhMuc { get; set; }

        public int? IDBangVatLieu { get; set; }

        public int? IDBangNhanCong { get; set; }

        public int? IDBangMayThiCong { get; set; }

        public int? IDNhomVatLieuToHop { get; set; }

        public string SoHieu { get; set; }

        public DateTime? NgayBanHanh { get; set; }
    }
}
