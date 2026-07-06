using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace WebAPI.Models.DeXuat
{
    public class Portal_DXCongViecNhanCongViewModel
    {
        public int Id { get; set; }
        public int IDDeXuat { get; set; }
        public int TotalRow { get; set; }
        public string MaHieu { get; set; }
        public string Vung { get; set; }
        public string KhuVuc { get; set; }
        public string Huyen { get; set; }
        public string Nhom { get; set; }
        public string LoaiCongViec { get; set; }
        public string CapBac { get; set; }
        public string TrinhDo { get; set; }
        public string DieuKienLamViec { get; set; }
        public string DonVi { get; set; }
        public string DonGia { get; set; }
        public string Ten { get; set; }
    }
}