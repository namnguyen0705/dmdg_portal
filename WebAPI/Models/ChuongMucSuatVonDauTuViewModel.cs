using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace WebAPI.Models
{
    public class ChuongMucSuatVonDauTuViewModel
    {
        public int Id { get; set; }
        public int IDSuatVonDauTu { get; set; }

        public string MaHieu { get; set; }

        public string LoaiCongTrinh { get; set; }

        public int? NoiDung { get; set; }

        public string GhiChu { get; set; }

        public int? IdParent { get; set; }

        public List<ChuongMucSuatVonDauTuViewModel> ChuongMucs { set; get; }
    }
}