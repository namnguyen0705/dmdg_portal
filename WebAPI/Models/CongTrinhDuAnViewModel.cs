using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace WebAPI.Models
{
    public class CongTrinhDuAnViewModel
    {
        public int IDCongTrinh { get; set; }
        public string TenCongTrinh { get; set; }
        public string DiaDiem { get; set; }
        public string ChuDauTu { get; set; }
        public decimal? TMDT { get; set; }
        public bool IsPublic { set; get; }
        public bool ConHieuLuc { set; get; }
        public string CreatedDate { set; get; }
        public string MoTa { set; get; }
        public string HieuLuc { set; get; }
        public string NguoiKy { set; get; }
        public string TrichYeu { set; get; }
        public int TotalRow { set; get; }
        public string TapTin { get; set; }
        public string NguoiTao { get; set; }
        public string TenTapTin { get; set; }
        public int DungLuongTapTin { get; set; }
        public string PublicBy { set; get; }
        public string PublicDate { set; get; }
        public string CompletedName { set; get; }
        public string PublicName { set; get; }
        public string DonViCungCapThongTin { get; set; }
        public string SoDienThoai { get; set; }
        public string DiaChiDonVi { get; set; }
        public string NgayCungCapThongTin { get; set; }
        public string DiaChiChuDauTu { get; set; }
        public string DiaDiemXayDung { get; set; }
        public string HinhThucDauTu { get; set; }
        public int? IdNhomDuAn { get; set; }
        public int? IdCapCongTrinh { get; set; }
        public int? IdNhomCongTrinh { get; set; }
        public string CongSuat { get; set; }
        public string NangLuc { get; set; }
        public string SoQuyetDinh { get; set; }
        public string NgayQuyetDinh { get; set; }
        public string TongMucDauTu_GhiChu { get; set; }
        public decimal? CPBoiThuongHoTroTaiDinhCu { get; set; }
        public string CPBoiThuongHoTroTaiDinhCu_GhiChu { get; set; }
        public decimal? CPXayDung { get; set; }
        public string CPXayDung_GhiChu { get; set; }
        public decimal? CPThietBi { get; set; }
        public string CPThietBi_GhiChu { get; set; }
        public decimal? CPQuanLyDuAn { get; set; }
        public string CPQuanLyDuAn_GhiChu { get; set; }
        public decimal? CPTuVanDauTuXayDung { get; set; }
        public string CPTuVanDauTuXayDung_GhiChu { get; set; }
        public decimal? CPKhac { get; set; }
        public string CPKhac_GhiChu { get; set; }
        public decimal? CPDuPhong { get; set; }
        public string CPDuPhong_GhiChu { get; set; }
        public DateTime? CompletedDate { get; set; }
    }
}