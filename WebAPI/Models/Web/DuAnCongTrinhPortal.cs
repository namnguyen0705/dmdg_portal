using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace Common
{
    public class DuAnCongTrinhPortal
    {
        public string TenDuAn { set; get; }
        public string DiaDiem { get; set; }
        public string ChuDauTu { set; get; }
        public double? TMDT { get; set; }
        public double? SuatDauTuGiaTri { get; set; }
        public string DuongDanFile { get; set; }
        public string TapTin { get; set; }
    }
}