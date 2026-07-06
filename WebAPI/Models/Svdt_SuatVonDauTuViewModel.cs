using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace WebAPI.Models
{
    public class Svdt_SuatVonDauTuViewModel
    {
        public int IDSuatVonDauTu { get; set; }
        public string DonViBanHanh { get; set; }
        public string SoQuyetDinh { get; set; }
        public int IDTinh { get; set; }
        public string Ten { get; set; }
        public string NgayBanHanh { set; get; }
        public string HieuLuc { set; get; }
        public string MoTa { set; get; }
        public string TrichYeu { set; get; }
        public string NguoiKy { set; get; }
        public string TapTin { set; get; }
        public string MaHieu { set; get; }
        public string TenTinh { set; get; }
        public bool? IsPublic { set; get; }
        public int TotalRow { set; get; }
        public bool? ConHieuLuc { set; get; }
        public string TenTapTin { get; set; }
        public int DungLuongTapTin { get; set; }
        public int TongFile { get; set; }
        public int? IdDonViBanHanh { get; set; }
        public string TemDonViBanHanh { get; set; }
        public int? HieuLucNew { get; set; }
        public string CompletedBy { get; set; }
        public DateTime? CompletedDate { get; set; }
        public string PublicBy { set; get; }
        public DateTime? PublicDate { set; get; }
        public DateTime? CreatedDate { set; get; }
        public string CompletedName { set; get; }
        public string PublicName { set; get; }
        public string NguoiTao { set; get; }
    }
}