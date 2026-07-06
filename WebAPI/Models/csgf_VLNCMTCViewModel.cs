using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace WebAPI.Models
{
    public class csgf_CCCPViewModel
    {
        public int ID { get; set; }
        public int? IDChiSoGia { get; set; }
        public string KhuVuc { get; set; }
        public int? NamCongBo { get; set; }
        public string TenCongTrinh { get; set; }
        public string LoaiCongTrinh { get; set; }
        public int? Thang { get; set; }
        public int? Quy { get; set; }
        public double? XayDung { get; set; }
        public double? ThietBi { get; set; }
        public double? Khac { get; set; }
        public int? ThangSoSanh { get; set; }
        public int? QuySoSanh { get; set; }
        public int? NamSoSanh { get; set; }
        public double? XayDungSoSanh { get; set; }
        public double? ThietBiSoSanh { get; set; }
        public double? KhacSoSanh { get; set; }
        public int TotalRow { get; set; }


    }
}