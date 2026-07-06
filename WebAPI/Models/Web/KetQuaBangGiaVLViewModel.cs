using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace WebAPI.Models.Web
{
    public class KetQuaBangGiaVLViewModel
    {
        public string Ma { set; get; }
        public string Ten { set; get; }
        public string Huyen { set; get; }
        public string TenNhom { set; get; }
        public string ChiTieuKyThuat { set; get; }
        public string QuyCach { set; get; }
        public string ThuongHieu { set; get; }
        public string XuatXu { set; get; }
        public string DieuKienThuongMai { set; get;}
        public string VanChuyen { set; get; }
        public string DonViTinh { set; get; }
        public string GhiChu { set; get; }
        public decimal? Gia { set; get; }
        public decimal? GiaVat { set; get; }
        public int TotalRow { set; get; }
    }
}