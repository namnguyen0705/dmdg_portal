using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace WebAPI.Models
{
    public class csgf_CheckFileViewModel
    {
        public int Sheet { get; set; }
        public int Row { get; set; }
        public string KhuVuc { get; set; }
        public string SoHieu { get; set; }
        public int Thang { get; set; }
        public int Quy { get; set; }
        public int NamCongBo { get; set; }
        public string ChiSoGia { get; set; }
        public int ThangSoSanh { get; set; }
        public int NamSoSanh { get; set; }
        public int QuySoSanh { get; set; }
        public string ChiSoGiaSoSanh { get; set; }
        public string VL { get; set; }
        public string NC { get; set; }
        public string MTC { get; set; }
        public string SoSanhVL { get; set; }
        public string SoSanhNC { get; set; }
        public string SoSanhMTC { get; set; }
    }
}