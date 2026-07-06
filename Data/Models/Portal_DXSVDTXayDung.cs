using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Data.Models
{
    public class Portal_DXSVDTXayDung
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int Id { get; set; }
        public int IdLoaiCongTrinh { get; set; }
        public string MaHieu { get; set; }
        public double? SuatVonDauTu { get; set; }
        public double? ChiPhiXayDung { get; set; }
        public double? ChiPhiThietBi { get; set; }
        public string CongTrinh { get; set; }
        public string DonVi { get; set; }
        public string GhiChu { get; set; }

        [ForeignKey("IdLoaiCongTrinh")]
        public virtual Portal_DXSVDTLoaiCongTrinh Portal_DXSVDTLoaiCongTrinh { set; get; }
    }
}
