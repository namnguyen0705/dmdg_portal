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
    public class Portal_CongViecGiaCaMayVaTBTC:CongViecBaseModel
    {
        [Display(Name = "Mã hiệu")]
        public string MaHieu { get; set; }
        [Display(Name = "Máy và thiết bị thi công")]
        public string MayVaThietBiThiCong { get; set; }
        [Display(Name = "Định mức chi phí gián tiếp (%) Khấu hao")]
        public double? KhauHao { get; set; }
        [Display(Name = "Định mức chi phí gián tiếp (%) Sửa chữa")]
        public double? SuaChua { get; set; }
        [Display(Name = "Định mức chi phí gián tiếp (%) Chi phí khác")]
        public double? ChiPhiKhac { get; set; }
        [Display(Name = "Định mức chi phí trực tiếp Tiêu hao nhiên liệu, năng lượng")]
        public double? TieuHaoNhienLieuNangLuong { get; set; }
        [Display(Name = "Định mức chi phí trực tiếp Nhân công điều khiển máy")]
        public double? NhanCongDkMay { get; set; }
        [Display(Name = "Giá ca máy (đồng) Chi phí nhiên liệu, năng lượng")]
        public double? CPNhienLieuNangLuong { get; set; }
        [Display(Name = "Giá ca máy (đồng) Chi phí tiền lương")]
        public double? ChiPhiTienLuong { get; set; }
        [Display(Name = "Giá ca máy (đồng) Tổng số")]
        public double? TongSo { get; set; }
     }
}
