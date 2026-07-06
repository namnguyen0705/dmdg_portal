using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace WebAPI.Models.DienDan
{
    public class DienDanTapTinDinhKemViewModel
    {
        public int Id { set; get; }
        public int? IdBaiViet { set; get; }
        public int? IdBinhLuan { set; get; }
        public string TenTapTin { set; get; }
        public double Size { set; get; }
        public string DuongDan { set; get; }
        public int View { set; get; }
    }
}