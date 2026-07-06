using Data.Abstract;
using Data.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace WebAPI.Models
{
    public class Portal_CongViecDinhMucViewModel: Portal_CongViecDinhMuc
    {
        public string VatLieuXayDung { get; set; }
        public int? ParentId { get; set; }
        public string MayThiBiThiCongSuDung { get; set; }
        public string NhanCong { get; set; }
        public string ThanhPhanHaoPhi { get; set; }
        public string TenCongTac { get; set; }
        public string CapCongTrinh { get; set; }
        public double? ChiPhiXayDung { get; set; }
        public double? DinhMucChiPhiTheoCPXD { get; set; } //Định mức chi phí (%) theo chi phí xây dựng
        public double? DinhMucChiPhiTheoCPTB { get; set; } //Định mức chi phí (%) theo chi phí thiết bị
        public double? GiaTriTuyetDoi { get; set; }
        public double? HeSoDieuChinh1 { get; set; }
        public double? HeSoDieuChinh2 { get; set; }
        public double? HeSoDieuChinhThuN { get; set; }
        public double? ChiPhiXayDungVaThietBi { get; set; }
        public double? ChiPhiThietBi { get; set; }
        public double? DinhMucChiPhi { get; set; }
        public double? HeSoDieuChinh { get; set; }
    }
}