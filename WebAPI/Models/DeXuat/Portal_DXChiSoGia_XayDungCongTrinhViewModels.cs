using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace WebAPI.Models.DeXuat
{
    public class Portal_DXChiSoGia_XayDungCongTrinhViewModels
    {
        public int Id { get; set; }
        public int TotalRow { get; set; }
        public int IDChiSoGia { get; set; }
        public string KhuVuc { get; set; }
        public int NamCongBo { get; set; }
        public string TenCongTrinh { get; set; }
        public string LoaiCongTrinh { get; set; }

        public double? ChiSoGia { get; set; }
        public int? Thang { get; set; }
        public int? Quy { get; set; }
        public int? ThangSoSanh { get; set; }
        public int? QuySoSanh { get; set; }
        public int? NamSoSanh { get; set; }
        public double? ChiSoGiaSoSanh { get; set; }
    }
}