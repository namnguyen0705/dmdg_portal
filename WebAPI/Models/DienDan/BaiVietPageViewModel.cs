using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using WebAPI.Infrastructure.Core;

namespace WebAPI.Models.DienDan
{
    public class BaiVietPageViewModel
    {
        public List<DienDanBaiVietViewModel> Ghims { set; get; }
        public PaginationSet<DienDanBaiVietViewModel> BaiViet { set; get; }
        public DienDanChuDeViewModel ChuDe { set; get; }
        public bool IsTaoChuDe { set; get; }
    }
}