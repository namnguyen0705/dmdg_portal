using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace WebAPI.Models.DeXuat
{
    public class Portal_DXCongViecVatLieuViewModel
    {
        public int Id { get; set; }
        public int IDDeXuat { get; set; }
        public int TotalRow { get; set; }
        public string MaHieu { get; set; }
        public string Huyen { get; set; }
        public string NhomVatLieu { get; set; }
        public string TenVatLieu { get; set; }
        public string DonViTinh { get; set; }
        public string ChiTieuKyThuat { get; set; }
        public string QuyCach { get; set; }
        public string ThuongHieu { get; set; }
        public string XuatXu { get; set; }
        public string DieuKienThuongMai { get; set; }
        public string VanChuyen { get; set; }
        public double? GiaChuaVAT { get; set; }
        public double? GiaVAT { get; set; }
    }
}