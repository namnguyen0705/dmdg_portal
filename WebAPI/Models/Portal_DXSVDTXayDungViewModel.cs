using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace WebAPI.Models
{
    public class Portal_DXSVDTXayDungViewModel
    {
        public int Id { get; set; }
        public int TotalRow { get; set; }
        public int IDDeXuat { get; set; }
        public string MaHieu { get; set; }
        public string CoQuanCongBo { get; set; }
        public string PhamVi { get; set; }
        public string SoHieu { get; set; }
        public string NgayThangVanBan { get; set; }
        public string HieuLuc { get; set; }
        public string LoaiCongTrinh { get; set; }
        public string NhomCongTrinh { get; set; }
        public string CongTrinh { get; set; }
        public string DonVi { get; set; }
        public string SuatVonDauTu { get; set; }
        public double? ChiPhiXayDung { get; set; }
        public double? ChiPhiThietBi { get; set; }
        public int TongFile { get; set; }
        public string TapTin { set; get; }
    }
}