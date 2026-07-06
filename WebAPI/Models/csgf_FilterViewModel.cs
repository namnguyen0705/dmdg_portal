using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace WebAPI.Models
{
    public class csgf_FilterViewModel
    {
        public int? Thang { get; set; }
        public int? Quy { get; set; }
        public int? NamCongBo { get; set; }
        public string KhuVuc { get; set; }
        public string LoaiCongTrinh { get; set; }
    }
}