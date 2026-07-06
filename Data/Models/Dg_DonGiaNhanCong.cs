using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Data.Models
{
    [Table("Dg_DonGiaNhanCong")]
    public class Dg_DonGiaNhanCong
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int IDDonGiaNhanCong { get; set; }

        public int? IDCongViecDonGia { get; set; }

        public double? DonGia { get; set; }

        public int? IDNhanCong { get; set; }

        public double? KhoiLuong { get; set; }

        public int? IDBangGiaNC { get; set; }

        public string MoTa { get; set; }
    }
}
