using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using Data.Models.BangGia;

namespace WebAPI.Models.Web
{
    public class TraCuuBangGiaViewModel
    {
        public TraCuuBangGiaViewModel()
        {
            DcDmTinhs = new List<Dc_dmTinhViewModel>();
            DmLoaiBangGias = new List<Bg_DmLoaiBangGia>();
            BangGias = new List<Bg_BangGia>();
            BangGia = new BgBangGiaViewModel();
            DonVis = new List<DonViBanHanhViewModel>();
            Nams = new List<int>();
            NamBanHanhs = new List<int>();
        }

        public List<Dc_dmTinhViewModel> DcDmTinhs { set; get; }
        public List<Bg_DmLoaiBangGia> DmLoaiBangGias { set; get; }
        public List<Bg_BangGia> BangGias { set; get; }
        public BgBangGiaViewModel BangGia { set; get; }
        public List<DonViBanHanhViewModel> DonVis { set; get; }
        public int? IdBangGia { set; get; }
        public int? IdLoaiBangGia { set; get; }
        public int? Nam { set; get; }
        public int? IdQuyThang { set; get; }
        public int? IdTinh { set; get; }
        public string TenTinh { set; get; }
        public string Lst { get; set; }
        public bool isExcel { get; set; }
        public List<int> Nams { get; set; }
        public List<int> NamBanHanhs { get; set; }
    }
}