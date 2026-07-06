using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace WebAPI.Models.DienDan
{
    public class DienDanNhomChuDeViewModel
    {
        public int Id { set; get; }
        public string Ten { set; get; }
        public string MoTa { set; get; }
        public int? SoThuTu { set; get; }
        public bool Status { set; get; }
        public List<DienDanChuDeViewModel> ChuDes { set; get; }
        public int NhomQuanTri { set; get; }
    }
}