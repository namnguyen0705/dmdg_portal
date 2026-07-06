using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace WebAPI.Models.DeXuat
{
    public class dx_ChiSoGia_DataPageViewModel
    {   public Portal_DXChiSoGiaViewModel ChiSoGiaChiTiet { get; set; }
        public List<int> NamCongBos { get; set; }
        public List<string> ThangQuys { get; set; }
        public List<string> KhuVucs { get; set; }
        public List<string> LoaiCongTrinhs { get; set; }
    }
}