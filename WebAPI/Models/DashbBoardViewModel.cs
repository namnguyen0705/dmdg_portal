using Data.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace WebAPI.Models
{
    public class DashbBoardViewModel
    {
        public int TinBaiChuaDuyet { get; set; }
        public int BinhLuanChuaDuyet { set; get; }
        public int YKienDongGop { set; get; }
        public int NSDLienHe { set; get; }
        public int DangKyNhanTin { set; get; }
        public int LinkWeb { set; get; }
        public int ChuDeCanDuyet { set; get; }
        public int DinhMuc { get; set; }
        public int DonGia { set; get; }
        public int GiaVatLieu { set; get; }
        public int GiaNhanCong { set; get; }
        public int GiaMayThiCong { set; get; }
        public int ChiSoGia { set; get; }
        public int SuatVonDauTu { set; get; }
        public int HopDong { set; get; }
        public int DinhMucChiPhi { set; get; }

        public int DX_DinhMuc { get; set; }
        public int DX_DonGia { set; get; }
        public int DX_GiaVatLieu { set; get; }
        public int DX_GiaNhanCong { set; get; }
        public int DX_GiaMayThiCong { set; get; }
        public int DX_ChiSoGia { set; get; }
        public int DX_SuatVonDauTu { set; get; }
        public int DX_HopDong { set; get; }
        public int DuAnCongTrinh { set; get; }

        public int DoanhNghiepGuiBaoGia { set; get; }
        public int BaiVietChuDe { set; get; }
        public List<PortalContact> contactView { get; set; }
        public List<PortalFeedback> feedBackView { get; set; }
        public int TinBaiViPham { get; set; }
        public int BinhLuanViPham { get; set; }
        public int DienDanBaiVietViPham { get; set; }
        public int DienDanBinhLuanViPham { get; set; }

        public int VanBanChuaDuyet { get; set; }
    }
}