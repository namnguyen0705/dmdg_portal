using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace WebAPI.Models.DeXuat
{
    public class Portal_DXCongViecGiaCaMayVaTBTCViewModel
    {
        public int Id { get; set; }
        public int IDDeXuat { get; set; }
        public int TotalRow { get; set; }
        public string Huyen { get; set; }
        public string MaHieu { get; set; }
        public string NhomMayVaThietBiThiCong { get; set; }
        public string MayVaThietBiThiCong { get; set; }
        public int SoCaNam { get; set; }
        public double? KhauHao { get; set; }
        public double? SuaChua { get; set; }
        public double? ChiPhiKhac { get; set; }
        public string TieuHaoNhienLieuNangLuong { get; set; }
        public double? TieuHaoNhienLieuSoTieuHao { get; set; }
        public string NhanCongDkMay { get; set; }
        public double? NhanCongSoTieuHao { get; set; }
        public double? NguyenGia { get; set; }
        public double? CPNhienLieuNangLuong { get; set; }
        public double? ChiPhiTienLuong { get; set; }
        public string DinhMucTieuHaoNhienLieuNangLuong { get; set; }
        public double? ChiNhanCongDieuKhienMay { get; set; }
        public double? TongSo { get; set; }

    }
}