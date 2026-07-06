using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace WebAPI.Models.DeXuat
{
    public class Portal_DXHopDongDuAnViewModel
    {
        public int ID { get; set; }
        public int IDDeXuat { get; set; }
        public string DonViCungCapThongTin { get; set; }
        public string DiaChiDonViCungCapThongTin { get; set; }
        public string SoDienThoaiDonViCungCapThongTin { get; set; }
        public string NgayThangCungCapThongTin { get; set; }
        public string ChuDauTu { get; set; }
        public string TenCongTrinh { get; set; }
        public string DiaChiChuDauTu { get; set; }
        public string HinhThucDauTu { get; set; }
        public string DiaDiem { get; set; }
        public string NhomDuAn { get; set; }
        public string CapCongTrinh { get; set; }
        public string NhomCongTrinh { get; set; }
        public string CongSuat { get; set; } 
        public string NangLuc { get; set; }
        public string SoQuyetDinh { get; set; }
        public string NgayQuyetDinh { get; set; }
        public string NguonVon { get; set; }
        public double? TongMucDauTu { get; set; }
        public string TongMucDauTu_GhiChu { get; set; }
        public double? CPBoiThuongHoTroTaiDinhCu { get; set; }
        public string CPBoiThuongHoTroTaiDinhCu_GhiChu { get; set; }
        public double? CPXayDung { get; set; }
        public string CPXayDung_GhiChu { get; set; }
        public double? CPThietBi { get; set; }
        public string CPThietBi_GhiChu { get; set; }
        public double? CPQuanLyDuAn { get; set; }
        public string CPQuanLyDuAn_GhiChu { get; set; }
        public double? CPTuVanDauTuXayDung { get; set; }
        public string CPTuVanDauTuXayDung_GhiChu { get; set; }
        public double? CPKhac { get; set; }
        public string CPKhac_GhiChu { get; set; }
        public double? CPDuPhong { get; set; }
        public string CPDuPhong_GhiChu { get; set; }
    }
}