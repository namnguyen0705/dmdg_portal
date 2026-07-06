using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace WebAPI.Models
{
    public class ChiPhiChiTietViewModel
    {
        public int IdChiPhiChiTiet { set; get; }
        public double GiaTri { set; get; }
        public double TyLe { set; get; }
        public string MoTa { set; get; }
        public string TenLoaiCongTrinh { set; get; }
        public string TenCapCongTrinh { set; get; }
        public string TenLoaiChiPhi { set; get; }
        public string ChiPhiXayDung { set; get; }
        public string ChiPhiThietBi { set; get; }
        public string HeSoDieuChinh { set; get; }
        public string DinhMucChiPhi { set; get; }
        public string TenQuyMo { set; get; }
        public string DonViTinh { set; get; }
        public int Loai { set; get; }
        public int TotalRow { set; get; }
        public string TenChiPhi { get; set; }
        public string TenDinhMuc { get; set; }
        public int IdChiPhiCha { get; set; }
        public string TenChiPhiCha { get; set; }
    }
}