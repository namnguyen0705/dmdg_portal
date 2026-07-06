
using System;
using System.Collections.Generic;

namespace WebAPI.Models
{
    public class DuAnCongTrinhViewModel
    {
        public int IdDuAn { set; get; }
        public string TenDuAn { set; get; }
        public int? IdGiaiDoanDuAn { get; set; }
        public virtual GiaiDoanDuAnViewModel GiaiDoanDuAn { get; set; }
        public DateTime? ThoiDiemXayDung { get; set; }
        public int? DuaVaoSuDungNam { get; set; }
        public int? DuaVaoSuDungThang { get; set; }
        public string DiaDiem { get; set; }
        public string ChuDauTu { set; get; }
        public string HinhThucDauTu { get; set; }
        public string NguonVon { get; set; }
        public int? IdLoaiCongTrinh { get; set; }
        public virtual LoaiCongTrinhViewModel LoaiCongTrinh { get; set; }
        public int? IdCapCongTrinh { get; set; }
        public virtual CapCongTrinhViewModel CapCongTrinh { get; set; }
        public int? IdNhomCongTrinh { get; set; }
        public virtual NhomCongTrinhViewModel NhomCongTrinh { get; set; }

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
        public ICollection<DuAnCongTrinhChiPhiViewModel> DuAnCongTrinhChiPhis { get; set; }
        public List<FileDuAnViewModel> ListFile { get; set; }
        public string TenCongTrinh { get; set; }
        public int? IdCongTrinh { get; set; }
        public string GhiChu { get; set; }
        public int? IdTinh { get; set; }
    }
}
