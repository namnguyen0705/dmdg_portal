using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace WebAPI.Models.Web
{
    public class KetQuaBangGiaNCViewModel
    {
        public string Ma { set; get; }
        public string Ten { set; get; }
        public string Vung { set; get; }
        public string KhuVuc { set; get; }
        public string Huyen { set; get; }
        public string TenNhom { set; get; }
        public string CapBac { set; get; }
        public string TrinhDo { set; get; }
        public string XuatXu { set; get; }
        public string DieuKienLamViec { set; get; }
        public string DonViTinh { set; get; }
        public decimal? Gia { set; get; }
        public string TapTin { set; get; }
        public int TotalRow { set; get; }
    }
}