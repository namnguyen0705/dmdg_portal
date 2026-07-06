using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace WebAPI.Models
{
    public class Hd_CongTrinhViewModel
    {
        public long IDCongTrinh { get; set; }

        public string TenCongTrinh { get; set; }

        public string DiaDiem { get; set; }

        public string ChuDauTu { get; set; }

        public double? TMDT { get; set; }

        public string LoaiCongTrinh { get; set; }

        public string NhomCongTrinh { get; set; }
        public string CapCongTrinh{ get; set; }
        public string NhomDuAn { get; set; }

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


        public string Tinh { get; set; }
        public int TotalRow { set; get; }
        public int TongFile { get; set; }
        public  IEnumerable<ListLinhVucDauThau> ListLinhVucDauThau { get; set; }
        public IEnumerable<ListTinhChatHopDong> ListTinhChatHopDong { get; set; }
        public IEnumerable<ListHinhThucLuaChonNhaThau> ListHinhThucLuaChonNhaThau { get; set; }
    }
    public class ListLinhVucDauThau
    {
        public int Id { get; set; }
        public string Ten { get; set; }
    }

    public class ListTinhChatHopDong
    {
        public int Id { get; set; }
        public string Ten { get; set; }
    }

    public class ListHinhThucLuaChonNhaThau
    {
        public int Id { get; set; }
        public string Ten { get; set; }
    }
}