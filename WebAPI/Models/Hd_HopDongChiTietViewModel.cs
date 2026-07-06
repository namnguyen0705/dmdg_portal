using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace WebAPI.Models
{
    public class Hd_HopDongChiTietViewModel
    {
        public long IDHopDong { get; set; }

        public long? IDCongTrinh { get; set; }

        public string LoaiHopDong { get; set; }

        public string ThoiGianThucHien { get; set; }

        public string Ten { get; set; }

        public string SoHopDong { get; set; }

        public double? GiaTrungThau { get; set; }

        public string HinhThucLuaChonNhaThau { get; set; }

        public double? GiaHopDong { get; set; }

        public double? GiaGoiThau { get; set; }
        public string SoKyHieuHopDong { get; set; }
        public string NgayKy { get; set; }
        public double? GiaTriQuyetToan { get; set; }
        public string GhiChu { get; set; }



        public string TenNhaThau { get; set; }
        public string TenLinhVuc { get; set; }
        public string TenTinhChat { get; set; }
        public int TotalRow { set; get; }
    }
}