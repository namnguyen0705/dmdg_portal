using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System;
using System.Collections.Generic;
using Data.Abstract;

namespace Data.Models
{
    [Table("DuAnCongTrinhs")]
    public class DuAnCongTrinh : Auditable
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int IdDuAn { set; get; }
        public string TenDuAn { set; get; }
        public int? IdGiaiDoanDuAn { get; set; }
        [ForeignKey("IdGiaiDoanDuAn")]
        public virtual GiaiDoanDuAn GiaiDoanDuAn { get; set; }
        public DateTime? ThoiDiemXayDung { get; set; }
        public int? DuaVaoSuDungNam { get; set; }
        public int? DuaVaoSuDungThang { get; set; }
        public string DiaDiem { get; set; }
        public string ChuDauTu { set; get; }
        public string HinhThucDauTu { get; set; }
        public string NguonVon { get; set; }
        public int? IdLoaiCongTrinh { get; set; }
        [ForeignKey("IdLoaiCongTrinh")]
        public virtual LoaiCongTrinh LoaiCongTrinh { get; set; }
        public int? IdCapCongTrinh { get; set; }
        [ForeignKey("IdCapCongTrinh")]
        public virtual CapCongTrinh CapCongTrinh { get; set; }
        public int? IdNhomCongTrinh { get; set; }
        [ForeignKey("IdNhomCongTrinh")]
        public virtual NhomCongTrinh NhomCongTrinh { get; set; }

        public string QuyMoCongSuatThietKeDonVi { get; set; }
        public double? QuyMoCongSuatThietKeGiaTri { get; set; }

        public string QuyChuanApDung { get; set; }
        public string TieuChuanApDung { get; set; }

        public double? TMDT { get; set; }
        public string SuatDauTuDonVi { get; set; }
        public string DuongDanFile { get; set; }
        public double? SuatDauTuGiaTri { get; set; }
        public int? Order { get; set; }
        public List<FileDuAn> ListFile { get; set; }
        public virtual ICollection<DuAnCongTrinhChiPhi> DuAnCongTrinhChiPhis { get; set; }
        public string TenCongTrinh { get; set; }
        public int? IdCongTrinh { get; set; }
        public string GhiChu { get; set; }
        public int? IdTinh { get; set; }
        public int? IdTinhCu { get; set; }
    }
}
