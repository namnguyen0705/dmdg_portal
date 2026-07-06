using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using WebAPI.Models.DeXuat;

namespace WebAPI.Models.Web
{
    public class TraCuuBangGiaThamKhaoViewModel
    {
        public TraCuuBangGiaThamKhaoViewModel()
        {
            DcDmTinhs = new List<Dc_dmTinhViewModel>();
            BangGias = new List<Portal_DXGiaVatLieuViewModel>();
            BangGia = new Portal_DXGiaVatLieuViewModel();
            Nams = new List<int>();
        }

        public List<Dc_dmTinhViewModel> DcDmTinhs { set; get; }
        public List<Portal_DXGiaVatLieuViewModel> BangGias { set; get; }
        public Portal_DXGiaVatLieuViewModel BangGia { set; get; }
        public int? IdBangGia { set; get; }
        public int? IdLoaiBangGia { set; get; }
        public int? Nam { set; get; }
        public int? IdQuyThang { set; get; }
        public int? IdTinh { set; get; }
        public string TenTinh { set; get; }
        public string Lst { get; set; }
        public List<int> Nams { get; set; }
    }
}