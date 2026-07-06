using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using WebAPI.Models.DeXuat;

namespace WebAPI.Models.Web
{
    public class TraCuuMayThiCongThamKhaoViewModel
    {
        public TraCuuMayThiCongThamKhaoViewModel()
        {
            DcDmTinhs = new List<Dc_dmTinhViewModel>();
            BangGias = new List<Portal_DXGiaMayThiCongViewModel>();
            BangGia = new Portal_DXGiaMayThiCongViewModel();
        }

        public List<Dc_dmTinhViewModel> DcDmTinhs { set; get; }
        public List<Portal_DXGiaMayThiCongViewModel> BangGias { set; get; }
        public Portal_DXGiaMayThiCongViewModel BangGia { set; get; }
        public int? IdBangGia { set; get; }
        public int? IdLoaiBangGia { set; get; }
        public int? Nam { set; get; }
        public int? IdQuyThang { set; get; }
        public int? IdTinh { set; get; }
        public string TenTinh { set; get; }
    }
}
