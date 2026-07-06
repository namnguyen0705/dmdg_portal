using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace WebAPI.Models.DeXuat
{
    public class Portal_DXCVDonGiaViewModel
    {
        public int Id { get; set; }
        public string Ma { get; set; }
        public string Ten { get; set; }
        public string DonVi { get; set; }
        public double? VatLieu { get; set; }
        public double? NhanCong { get; set; }
        public double? MayThiCong { get; set; }
        public double? DonGia { get; set; }
        public int IDChuongMuc { get; set; }
        public int TotalRow { get; set; }
    }
}