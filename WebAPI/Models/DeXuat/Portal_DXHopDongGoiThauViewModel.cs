using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace WebAPI.Models.DeXuat
{
    public class Portal_DXHopDongGoiThauViewModel
    {
        public int ID { get; set; }
        public int TotalRow { get; set; }
        public int IDDuAn { get; set; }
        public string TenGoiThau { get; set; }
        public double? GiaGoiThau { get; set; }
        public double? GiaTrungThau { get; set; }
        public string HinhThucLuaChonNhaThau { get; set; }
        public string LinhVucDauThau { get; set; }
        public string LoaiHopDong { get; set; }
        public double? GiaHopDong { get; set; }
        public string TinhChatHopDong { get; set; }
        public string SoHopDong { get; set; }
        public string NgayKyHopDong { get; set; }
        public string ThoiGianThucHienHopDong { get; set; }
        public double? GiaTriQuyetToan { get; set; }
        public string GhiChu { get; set; }
    }
}
