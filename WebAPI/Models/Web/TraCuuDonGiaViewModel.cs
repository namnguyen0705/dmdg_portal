using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace WebAPI.Models.Web
{
    public class TraCuuDonGiaViewModel
    {
        public TraCuuDonGiaViewModel()
        {
            DonGias = new List<Dg_DonGiaViewModel>();
            DcDmTinhs = new List<Dc_dmTinhViewModel>();
            DmLoaiDonGias = new List<Dg_dmLoaiDonGiaViewModel>();
            DonGia = new Dg_DonGiaViewModel();
            DonVis = new List<DonViBanHanhViewModel>();
            Nams = new List<int>();
            NamBanHanhs = new List<int>();
        }

        public List<Dg_DonGiaViewModel> DonGias { set; get; }
        public List<Dc_dmTinhViewModel> DcDmTinhs { set; get; }
        public List<Dg_dmLoaiDonGiaViewModel> DmLoaiDonGias { set; get; }
        public List<DonViBanHanhViewModel> DonVis { set; get; }
        public Dg_DonGiaViewModel DonGia { set; get; }
        public int? IdDonGia { set; get; }
        public int? IdLoaiDonGia { set; get; }
        public int? IdTinh { set; get; }
        public int? IdQuyThang { set; get; }
        public int? Nam { set; get; }
        public string Lst { get; set; }
        public List<int> Nams { get; set; }
        public List<int> NamBanHanhs { get; set; }
    }
}