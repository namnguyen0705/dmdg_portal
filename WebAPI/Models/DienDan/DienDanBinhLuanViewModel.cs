using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace WebAPI.Models.DienDan
{
    public class DienDanBinhLuanViewModel
    {
        public DienDanBinhLuanViewModel()
        {
            TapTinDinhKems = new List<DienDanTapTinDinhKemViewModel>();
        }
        public int Id { set; get; }
        public int IdBaiViet { set; get; }
        [AllowHtml]
        public string NoiDung { set; get; }
        public string TenTaiKhoanTao { set; get; }
        public string Avatar { set; get; }
        public int SoLike { set; get; }
        public bool? IsLike { set; get; }
        public DateTime? UpdatedDate { set; get; }
        public DateTime? CreatedDate { set; get; }
        public List<HttpPostedFileBase> TapTins { set; get; }
        public List<DienDanTapTinDinhKemViewModel> TapTinDinhKems { set; get; }
        public bool? isViPham { get; set; }
    }
}