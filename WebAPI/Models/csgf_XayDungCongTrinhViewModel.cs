using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace WebAPI.Models
{
    public class csgf_XayDungCongTrinhViewModel
    {
        public int ID { get; set; }
        public int? IDChiSoGia { get; set; }
        public string KhuVuc { get; set; }
        public int? NamCongBo { get; set; }
        public string TenCongTrinh { get; set; }
        public string LoaiCongTrinh { get; set; }
        public double? ChiSoGia { get; set; }
        public int? Thang { get; set; }
        public int? Quy { get; set; }
        public int? ThangSoSanh { get; set; }
        public int? QuySoSanh { get; set; }
        public int? NamSoSanh { get; set; }
        public double? ChiSoGiaSoSanh { get; set; }
        public int TotalRow { get; set; }
    }
}