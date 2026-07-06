using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using WebAPI.Infrastructure.Core;

namespace WebAPI.Models.DienDan
{
    public class BinhLuanPageViewModel
    {
        public PaginationSet<DienDanBinhLuanViewModel> BinhLuans { set; get; }
        public DienDanBaiVietViewModel BaiViet { set; get; }
        public DienDanBinhLuanViewModel BinhLuan { set; get; }
        public DienDanChuDeViewModel ChuDe { set; get; }
        public int IdBaiViet { set; get; }
        [AllowHtml]
        public string NoiDung { set; get; }

        public bool IsTaoChuDe { set; get; }
    }
}