using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Data.Models
{
    public class Portal_DXChiSoGia_XayDungCongTrinhs
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int Id { get; set; }
        public int IDChiSoGia { get; set; }
        public string KhuVuc { get; set; }
        public int? NamCongBo { get; set; }
        public string TenCongTrinh { get; set; }
        public string LoaiCongTrinh { get; set; }

        public double? ChiSoGia { get; set; }
        public int? Thang { get; set; }
        public int? Quy { get; set; }
        public int? ThangSoSanh { get; set; }
        public int? QuySoSanh { get; set; }
        public int? NamSoSanh { get; set; }
        public double? ChiSoGiaSoSanh { get; set; }
        

        [ForeignKey("IDChiSoGia")]
        public virtual Portal_DXChiSoGia Portal_DXChiSoGia { set; get; }
    }
}
