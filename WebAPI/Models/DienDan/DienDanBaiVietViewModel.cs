using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace WebAPI.Models.DienDan
{
    public class DienDanBaiVietViewModel
    {
        public DienDanBaiVietViewModel()
        {
            TapTins = new List<HttpPostedFileBase>();
            TapTinDinhKems = new List<DienDanTapTinDinhKemViewModel>();
        }
        public int Id { set; get; }
        public int IdChuDe { set; get; }
        public string Ten { set; get; }
        public string Alias { set; get; }
        public string MoTa { set; get; }
        [AllowHtml]
        public string NoiDung { set; get; }
        public int View { set; get; }
        public int SoBinhLuan { set; get; }
        public string TenTaiKhoanTao { set; get; }
        public bool Ghim { set; get; }
        public bool FlagHome { set; get; }
        public bool Status { set; get; }
        public DateTime? UpdatedDate { set; get; }
        public int PheDuyet { set; get; }
        public string Avatar { set; get; }
        public int SoLike { set; get; }
        public bool? IsLike { set; get; }
        public DateTime? CreatedDate { set; get; }
        public string CreatedBy { set; get; }
        //add
        public List<HttpPostedFileBase> TapTins { set; get; }
        public List<DienDanBinhLuanViewModel> BinhLuans { set; get; }
        public List<DienDanTapTinDinhKemViewModel> TapTinDinhKems { set; get; }
        public DienDanChuDeViewModel ChuDe { set; get; }
        public bool? isViPham { get; set; }
    }
}