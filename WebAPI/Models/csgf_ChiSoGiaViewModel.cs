using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace WebAPI.Models
{
    public class Csgf_ChiSoGiaViewModel
    {
        public int IDChiSoGia { get; set; }
        public string DonViBanHanh { get; set; }
        public string TenChiSoGia { get; set; }
        public string NgayBanHanh { get; set; }
        public string TenTinh { set; get; }
        public string HieuLuc { set; get; }
        public string TenLoaiChiSoGia { set; get; }
        public string NguoiKy { set; get; }
        public string MoTa { set; get; }
        public string TapTin { set; get; }
        public int TotalRow { set; get; }
        public int IDTinh { get; set; }
        public string SoHieu { get; set; }
        public string NgayThangVanBan { get; set; }
        public int? NamGoc { get; set; }
        public int? IdDonViBanHanh { get; set; }
        public string NoiDung { get; set; }
        public string TrichYeu { get; set; }
        public bool? IsPublic { get; set; }
        public bool? ConHieuLuc { get; set; }
        public string TenTapTin { get; set; }
        public string TemDonViBanHanh { get; set; }
        public int DungLuongTapTin { get; set; }
        public int TongFile { get; set; }
        public int? HieuLucNew { get; set; }
        public int? NamApDung { get; set; }
        public string CompletedBy { get; set; }
        public DateTime? CompletedDate { get; set; }
        public string PublicBy { set; get; }
        public DateTime? PublicDate { set; get; }
        public string CompletedName { set; get; }
        public string PublicName { set; get; }
        public string NguoiTao { set; get; }
        public DateTime? CreatedDate { set; get; }
    }
}