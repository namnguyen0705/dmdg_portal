using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace WebAPI.Models.DeXuat
{
    public class Portal_DXChiSoGia_VLNCMTCViewModels
    {
        public int Id { get; set; }
        public int TotalRow { get; set; }
        public int IDChiSoGia { get; set; }
        public string KhuVuc { get; set; }
        public int NamCongBo { get; set; }
        public string TenCongTrinh { get; set; }
        public string LoaiCongTrinh { get; set; }
        public int? Thang { get; set; }
        public int? Quy { get; set; }
        public double? VL { get; set; }
        public double? NC { get; set; }
        public double? MTC { get; set; }
        public int? ThangSoSanh { get; set; }
        public int? QuySoSanh { get; set; }
        public int? NamSoSanh { get; set; }
        public double? SoSanhVL { get; set; }
        public double? SoSanhNC { get; set; }
        public double? SoSanhMTC { get; set; }
    }
}