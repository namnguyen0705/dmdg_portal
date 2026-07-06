using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace WebAPI.Models.Web
{
    public class KetQuaBangGiaMTCViewModel
    {
        public string Ma { set; get; }
        public string Ten { set; get; }
        public string TenNhom { set; get; }
        public string DonViTinh { set; get; }
        public decimal? Gia { set; get; }
        public double? KhauHao { set; get; }
        public double? SuaChua { set; get; }
        public double? ChiPhiKhac { set; get; }
        public string TieuHaoNhienLieuNangLuong { set; get; }
        public string NhanCongDieuKhienMay { set; get; }
        public double? ChiPhiNhienLieuNangLuong { set; get; }
        public double? ChiPhiTienLuong { set; get; }
        public double? NguyenGia { set; get; }
        public string DinhMucTieuHaoNhienLieuNangLuong { set; get; }
        public string ThuongHieu { set; get; }
        public string XuatXu { set; get; }
        public string Huyen { set; get; }
        public string TenNhomMayThiCong { set; get; }
        public decimal? SoCaNam { set; get; }
        public decimal? ChiPhiNhanCongDieuKhienMay { set; get; }
        public decimal? ChiPhiNhienLieu { set; get; }
        public decimal? GiaVat { set; get; }
        public string GhiChu { set; get; }
        public int TotalRow { set; get; }
    }
}