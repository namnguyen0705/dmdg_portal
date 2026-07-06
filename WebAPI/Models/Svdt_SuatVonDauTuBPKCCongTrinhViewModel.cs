using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace WebAPI.Models
{
    public class Svdt_SuatVonDauTuBPKCCongTrinhViewModel
    {
        public int IDSuatVonDauTuBPKCCongTrinh { get; set; }

        public int? IdLoaiCongTrinh { get; set; }

        public string MaHieu { get; set; }

        public string BoPhanKetCau { get; set; }

        public string DonVi { set; get; }

        public double? GiaBoPhanKetCau { get; set; }

        public int TotalRow { set; get; }
    }
}