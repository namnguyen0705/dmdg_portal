using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace WebAPI.Models.DeXuat
{
    public class Portal_DXCongViecHopDongXayDungViewModel
    {
        public int Id { get; set; }
        public int TotalRow { get; set; }
        public int IDDeXuat { get; set; }
        public string GoiThau { get; set; }
        public string DuAn { get; set; }
        public string DiaDiem { get; set; }
        public double? TongMucDauTu { get; set; }
        public double? GiaGoiThau { get; set; }
        public double? GiaTrungThau { get; set; }
        public string HinhThucLuaChonNhaThau { get; set; }
        public double? GiaTriHopDong { get; set; }
        public string NgayKyHopDong { get; set; }
        public double? GiaTriQuyetToan { get; set; }
    }
}