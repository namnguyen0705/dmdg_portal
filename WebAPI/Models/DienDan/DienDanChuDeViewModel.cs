using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace WebAPI.Models.DienDan
{
    public class DienDanChuDeViewModel
    {
        public int Id { set; get; }
        public int IdNhomChuDe { set; get; }
        public string Ten { set; get; }
        public string Alias { set; get; }
        public string Icon { set; get; }
        public int? SoThuTu { set; get; }
        public int SoChuDe { set; get; }
        public int SoBaiViet { set; get; }
        public string MoTa { set; get; }
        public bool Status { set; get; }
        public DienDanNhomChuDeViewModel NhomChuDe { set; get; }
        //add
        public List<DienDanBaiVietViewModel> BaiViets { set; get; }
    }
}