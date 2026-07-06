using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace WebAPI.Models
{
    public class Svdt_SuatVonDauTuCongTrinhViewModel
    {
        public int IDSuatVonDauTuCongTrinh { get; set; }
        public double? SuatVonDauTu { get; set; }
        public double? ChiPhiXayDung { get; set; }
        public double? ChiPhiThietBi { get; set; }
        public string LoaiCongTrinh { set; get; }
        public string CongTrinh { set; get; }
        public string DonVi { set; get; }
        public string MaHieu { set; get; }
        public string GhiChu { set; get; }
        public int IdLoaiCongTrinh { set; get; }

        public int? TotalRow { set; get; }
    }
}