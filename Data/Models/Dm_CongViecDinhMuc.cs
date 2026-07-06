using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Data.Models
{
    [Table("Dm_CongViecDinhMuc")]
    public class Dm_CongViecDinhMuc
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int IDCongViecDinhMuc { get; set; }

        public string Ma { get; set; }

        public string Ten { get; set; }

        public string DonViTinh { get; set; }

        public int? IDChuongMucDinhMuc { get; set; }

        public string MoTa { get; set; }

        public double? VatLieuKhac { get; set; }

        public double? NhanCongKhac { get; set; }

        public double? MayThiCongKhac { get; set; }

        public bool? TinhChiPhiKhac { get; set; }

        public double? NC_SoCa { get; set; }

        public double? NC_LaoDong { get; set; }

        public double? MTC_SoCaNam { get; set; }

        public double? MTC_DMKhauHao { get; set; }

        public double? MTC_DMSuaChua { get; set; }

        public double? MTC_DMChiPhiKhac { get; set; }
    }
}
