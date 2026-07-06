using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace WebAPI.Models
{
    public class Dm_dmCongViecViewModel
    {
        public int IDCongViecDinhMuc { get; set; }
        public int IDChuongMucDinhMuc { set; get; }

        public string Ma { get; set; }

        public string Ten { get; set; }

        public string DonViTinh { get; set; }
        public string MoTa { get; set; }
        public string TenDinhMuc { set; get; }
        public string TenChuongMuc { set; get; }
        public string SoHieu { get; set; }

        public string NgayBanHanh { get; set; }
        public List<HaoPhiDinhMucViewModel> HapPhiDinhMucs { set; get; }
        public int TotalRow { set; get; }
    }
}