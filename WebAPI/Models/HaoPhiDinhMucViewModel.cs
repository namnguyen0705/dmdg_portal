using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace WebAPI.Models
{
    public class HaoPhiDinhMucViewModel
    {
        public int IdCongViec { set; get; }
        public string MaHaoPhi { set; get; }
        public string MaHieu { set; get; }
        public string DonViTinhHaoPhi { set; get; }
        public string DonViTinh { set; get; }
        public string TenHaoPhi { set; get; }
        public string KhoiLuong { set; get; }
        public bool Nhom { set; get; }
    }
}