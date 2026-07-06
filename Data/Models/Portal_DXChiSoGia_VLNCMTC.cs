using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Data.Models
{
    public class Portal_DXChiSoGia_VLNCMTCs
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int Id { get; set; }
        public int IDChiSoGia { get; set; }
        public string KhuVuc { get; set; }
        public int? NamCongBo { get; set; }
        public string TenCongTrinh { get; set; }
        public string LoaiCongTrinh { get; set; }
        public int? Thang { get; set; }
        public int? Quy { get; set; }
        public double? VL { get; set; }
        public double? NC { get; set; }
        public double? MTC { get; set; }
        public int? ThangSoSanh { get; set; }
        public int? QuySoSanh { get; set; }
        public int? NamSoSanh { get; set; }
        public double? SoSanhVL { get; set; }
        public double? SoSanhNC { get; set; }
        public double? SoSanhMTC { get; set; }

        [ForeignKey("IDChiSoGia")]
        public virtual Portal_DXChiSoGia Portal_DXChiSoGia { set; get; }
    }
}
