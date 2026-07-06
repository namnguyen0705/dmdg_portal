using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace WebAPI.Models.DeXuat
{
    public class Portal_DXHPDinhMucViewModel
    {
        public int Id { get; set; }
        public string MaHieu { get; set; }
        public string Ten { get; set; }
        public string DonVi { get; set; }
        public string KhoiLuong { get; set; }
        public int LoaiHaoPhi { get; set; } // 1-VL 2-NC 3-MTC
        public int IDCongViec { get; set; }
    }
}