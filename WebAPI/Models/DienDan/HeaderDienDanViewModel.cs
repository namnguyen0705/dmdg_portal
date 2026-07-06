using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace WebAPI.Models.DienDan
{
    public class HeaderDienDanViewModel
    {
        public HeaderDienDanViewModel()
        {

            BaiVietNongs = new List<DienDanBaiVietViewModel>();
            BaiVietMoiNhats = new List<DienDanBaiVietViewModel>();
            BaiVietXemNhieuNhats = new List<DienDanBaiVietViewModel>();
            BaiGhims = new List<DienDanBaiVietViewModel>();
        }
        public List<DienDanBaiVietViewModel> BaiVietNongs { set; get; }
        public List<DienDanBaiVietViewModel> BaiVietXemNhieuNhats { set; get; }
        public List<DienDanBaiVietViewModel> BaiVietMoiNhats { set; get; }
        public List<DienDanBaiVietViewModel> BaiGhims { set; get; }
    }
}