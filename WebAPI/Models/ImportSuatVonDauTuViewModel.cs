using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace WebAPI.Models
{
    public class ImportSuatVonDauTuViewModel
    {
        public int IdSuatVonDauTu { get; set; }
        public List<GC> GC { get; set; }
        public List<SV> SV { get; set; }
        public List<BPKC> BPKC { get; set; }
    }

    public class svdt_LoaiCongTrinh
    {
        public int Id { get; set; }
        public string MaHieu { get; set; }
    }

    public class GC
    {
        public string MaHieu { get; set; }
        public string LoaiCongTrinh { get; set; }
        public string NoiDung { get; set; }
        public string GhiChu { get; set; }
        public string MaCapTren { get; set; }
    }

    public class SV
    {
        public string MaCapTren { get; set; }
        public string MaHieu { get; set; }
        public string CongTrinh { get; set; }
        public string DonVi { get; set; }
        public double? SuatVonDauTu { get; set; }
        public double? ChiPhiXayDung { get; set; }
        public double? ChiPhiThietBi { get; set; }
    }

    public class BPKC
    {
        public string MaCapTren { get; set; }
        public string MaHieu { get; set; }
        public string BoPhanKetCau { get; set; }
        public string DonVi { get; set; }
        public double? GiaBoPhanKetCau { get; set; }
    }
}