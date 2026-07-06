using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace WebAPI.Models
{
    public class Svdt_GXDTHBoPhanKetCauViewModel
    {
        public int IDSuatVonDauTuBPKCCongTrinh { get; set; }
        public double? GiaBoPhanKetCau { get; set; }
        public string MaHieu { set; get; }
        public string BoPhanKetCau { set; get; }
        public string DonVi { set; get; }
        public int IdLoaiCongTrinh { set; get; }
        public int? TotalRow { set; get; }
    }
}