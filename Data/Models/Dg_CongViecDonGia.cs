using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Data.Models
{
    [Table("Dg_CongViecDonGia")]
    public class Dg_CongViecDonGia
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int IDCongViecDonGia { get; set; }

        public string Ma { get; set; }

        public string Ten { get; set; }

        public int? IDChuongMucDonGia { get; set; }

        public int? IDDonGiaVL { get; set; }

        public int? IDDonGiaNC { get; set; }

        public int? IDDonGiaMTC { get; set; }

        public string DonViTinh { get; set; }

        public int? IDCongViecDinhMuc { get; set; }

        public double? VatLieuKhac { get; set; }

        public double? NhanCongKhac { get; set; }

        public double? MayThiCongKhac { get; set; }

        public bool? TinhChiPhiKhac { get; set; }
    }
}
