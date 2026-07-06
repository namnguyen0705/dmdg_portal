using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace WebAPI.Models
{
    public class Portal_DXSVDTBoPhanViewModel
    {

        public int Id { get; set; }
        public int TotalRow { get; set; }
        public int IDDeXuat { get; set; }
        public string MaHieu { get; set; }
        public string CoQuanCongBo { get; set; }
        public string PhamVi { get; set; }
        public string SoHieu { get; set; }
        public string NgayThangVanBan { get; set; }
        public string HieuLuc { get; set; }
        public string LoaiCongTrinh { get; set; }
        public string NhomCongTrinh { get; set; }
        public string CongTrinh { get; set; }
        public string BoPhanKetCau { get; set; }
        public string DonVi { get; set; }
        public string GiaBoPhanKetCau { get; set; }

    }
}