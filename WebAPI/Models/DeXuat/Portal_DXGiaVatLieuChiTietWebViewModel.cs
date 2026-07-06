using Data.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace WebAPI.Models.DeXuat
{
    public class Portal_DXGiaVatLieuChiTietWebViewModel
    {
        public List<Portal_DXGiaVatLieu> BangGia { set; get; }

        public List<Portal_DXGiaVatLieuTapTins> TapTin { set; get; }
    }
}