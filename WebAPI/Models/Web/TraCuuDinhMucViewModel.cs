using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using WebAPI.Controllers.Web;

namespace WebAPI.Models.Web
{
    public class TraCuuDinhMucViewModel
    {
        public TraCuuDinhMucViewModel()
        {
            DmDinhMuc = new Dm_DinhMucViewModel();
            DmDinhMucs = new List<Dm_DinhMucViewModel>();
            DcDmTinhs = new List<Dc_dmTinhViewModel>();
            DmDmNhomDinhMucs = new List<Dm_dmNhomDinhMucViewModel>();
            DmChuongMucDinhMucViewModels = new List<TreeViewModel>();
            DonVis = new List<DonViBanHanhViewModel>();
            Nams = new List<int>();
        }
        public List<Dm_DinhMucViewModel> DmDinhMucs { set; get; }
        public List<Dc_dmTinhViewModel> DcDmTinhs { set; get; }
        public List<Dm_dmNhomDinhMucViewModel> DmDmNhomDinhMucs { set; get; }
        public List<Dm_dmCongViecViewModel> DmDmCongViecViewModels { set; get; }
        public Dm_DinhMucViewModel DmDinhMuc { set; get; }
        public List<TreeViewModel> DmChuongMucDinhMucViewModels { set; get; }
        public List<DonViBanHanhViewModel> DonVis { set; get; }
        public int? IdDinhMuc { set; get; }
        public int? IdNhomDinhMuc { set; get; }
        public int? IdTinh { set; get; }
        public int? IdQuyThang { set; get; }
        public int? Nam { set; get; }
        public int Loai { set; get; }
        public string TenDinhMuc { get; set; }
        public string Lst { get; set; }
        public List<int> Nams { get; set; }
    }
}