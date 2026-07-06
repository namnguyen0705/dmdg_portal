using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace WebAPI.Models
{
    public class csgf_DataPageViewModel
    {
        public Csgf_ChiSoGiaViewModel ChiSoGiaChiTiet { get; set; }
        public List<int> NamCongBos { get; set; }
        public List<string> ThangQuys { get; set; }
        public List<string> KhuVucs { get; set; }
        public List<string> LoaiCongTrinhs { get; set; }
        public string NamCongBo { get; set; }
    }
}