using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Data.Models
{
    [Table("Dg_DonGiaMayThiCong")]
    public class Dg_DonGiaMayThiCong
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int IDDonGiaMayThiCong { get; set; }

        public int? IDCongViecDonGia { get; set; }

        public double? DonGia { get; set; }

        public int? IDMayThiCong { get; set; }

        public double? KhoiLuong { get; set; }

        public int? IDBangGiaMTC { get; set; }

        public string MoTa { get; set; }
    }
}
