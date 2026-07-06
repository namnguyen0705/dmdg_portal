using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace WebAPI.Models.Web
{
    public class TraCuuDuAnViewModel
    {
        public TraCuuDuAnViewModel()
        {
            
        }

        public int IdDuAn { set; get; }
        public string TenDuAn { set; get; }
        public int? IdGiaiDoanDuAn { get; set; }
        public int? ThoiDiemXayDung { get; set; }
        public int? DuaVaoSuDungNam { get; set; }
        public int? DuaVaoSuDungThang { get; set; }
        public string DiaDiem { get; set; }
        public string ChuDauTu { set; get; }
        public string HinhThucDauTu { get; set; }
        public string NguonVon { get; set; }
        public int? IdLoaiCongTrinh { get; set; }
        public int? IdCapCongTrinh { get; set; }
        public int? IdNhomCongTrinh { get; set; }
        public string QuyMoCongSuatThietKeDonVi { get; set; }
        public double? QuyMoCongSuatThietKeGiaTri { get; set; }
        public string QuyChuanApDung { get; set; }
        public string TieuChuanApDung { get; set; }
        public double? TMDT { get; set; }
        public string SuatDauTuDonVi { get; set; }
        public string DuongDanFile { get; set; }
        public double? SuatDauTuGiaTri { get; set; }
        public int? Order { get; set; }
        public bool Status { get; set; }
    }
}