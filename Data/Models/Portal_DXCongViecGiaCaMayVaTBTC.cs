using Data.Abstract.DeXuat;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Data.Models
{
    public class Portal_DXCongViecGiaCaMayVaTBTC
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int Id { get; set; }

        public int IDDeXuat { get; set; }
        [Display(Name = "Vùng/khu vực/huyện")]
        public string Huyen { get; set; } 
        [Display(Name = "Mã hiệu(*)")]
        public string MaHieu { get; set; }
        [Display(Name = "Nhóm máy và thiết bị thi công")]
        public string NhomMayVaThietBiThiCong { get; set; }
        [Display(Name = "Máy và thiết bị thi công(*)")]
        public string MayVaThietBiThiCong { get; set; }
        [Display(Name = "Số ca năm(*)")]
        public int SoCaNam { get; set; }
        [Display(Name = "Khấu hao")]
        public double? KhauHao { get; set; }
        [Display(Name = "Sửa chữa")]
        public double? SuaChua { get; set; }
        [Display(Name = "Chi phí khác")]
        public double? ChiPhiKhac { get; set; }
        [Display(Name = "Định mức tiêu hao nhiên liệu, năng lượng(1ca)")]
        public string DinhMucTieuHaoNhienLieuNangLuong { get; set; }
        [Display(Name = "Nhân công điều khiển máy")]
        public string NhanCongDkMay { get; set; }
        [Display(Name = "Nguyên giá")]
        public double? NguyenGia { get; set; }
        [Display(Name = "Chi phí nhiên liệu, năng lượng(đồng/ca)")]
        public double? CPNhienLieuNangLuong { get; set; }
        [Display(Name = "Chi phí nhân công điều khiển máy(đồng/ca)")]
        public double? ChiNhanCongDieuKhienMay { get; set; }
        [Display(Name = "Tổng số(đồng/ca)")]
        public double? TongSo { get; set; }

        [ForeignKey("IDDeXuat")]
        public virtual Portal_DXGiaMayThiCong Portal_DXGiaMayThiCong { set; get; }
    }
}
