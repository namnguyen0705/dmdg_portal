using Dapper;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Web;

namespace WebAPI.Models.DeXuat
{
    public class PortalTraCuu_DonGiaViewModel
    {
        public PortalTraCuu_DonGiaViewModel()
        {
            DonGias = new List<Portal_DXDonGiaViewModel>();
            DcDmTinhs = new List<Dc_dmTinhViewModel>();
            DonGia = new Portal_DXDonGiaViewModel();
            Nams = new List<int>();
        }

        public List<Portal_DXDonGiaViewModel> DonGias { set; get; }
        public List<Dc_dmTinhViewModel> DcDmTinhs { set; get; }
        public Portal_DXDonGiaViewModel DonGia { set; get; }
        public int? IdDonGia { set; get; }
        public int? IdTinh { set; get; }
        public int? Nam { set; get; }
        public string Lst { get; set; }
        public List<int> Nams { set; get; }
    }
}