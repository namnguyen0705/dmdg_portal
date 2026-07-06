using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace WebAPI.Models
{
    public class DonGiaCongViecViewModel
    {
        public int IDChuongMucDonGia { set; get; }
        public int IDCongViecDinhMuc { get; set; }

        public string Ma { get; set; }

        public string Ten { get; set; }

        public string DonViTinh { get; set; }
        public string MoTa { get; set; }
        public string TenDonGia { set; get; }
        public string SoHieu { get; set; }

        public string NgayBanHanh { get; set; }
        public decimal DG_VatLieu { set; get; }
        public decimal DG_NhanCong { set; get; }
        public decimal DG_MayThiCong { set; get; }
        public decimal DG { set; get; }
        public int TotalRow { set; get; }
    }
}