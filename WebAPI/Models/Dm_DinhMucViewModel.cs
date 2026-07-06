using Data.Models.BangGia;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace WebAPI.Models
{
    public class Dm_DinhMucViewModel
    {
        public int IDDinhMuc { get; set; }

        public string Ma { get; set; }

        public string Ten { get; set; }

        public int? IDNhomDinhMuc { get; set; }

        public int? IDBangVatLieu { get; set; }

        public int? IDBangNhanCong { get; set; }

        public int? IDBangMayThiCong { get; set; }

        public int? IDNhomVatLieuToHop { get; set; }
        public string MoTa { set; get; }
        public string SoHieu { get; set; }

        public string NgayBanHanh { get; set; }
        public string NgayHieuLuc { get; set; }
        public string TapTin { set; get; }
        public string TenTinh { set; get; }
        public string HieuLuc { set; get; }
        public string TrichYeu { set; get; }
        public string TenLoaiDinhMuc { set; get; }
        public string NguoiKy { set; get; }
        public int? Loai { set; get; }
        public int IDTinh { set; get; }
        public int IdDonViBanHanh { set; get; }
        public bool IsPublic { set; get; }
        public string CreatedDate { set; get; }
        public int TotalRow { set; get; }
        public string NguoiTao { get; set; }
        public string TemDonViBanHanh { get; set; }

        public int TongFile { get; set; }
        public int IdThayTheDinhMuc { get; set; }
        public virtual Dm_DinhMucViewModel ThayTheDinhMuc { get; set; }
        public IEnumerable<Dm_DinhMucViewModel> DuocThayTheDinhMuc { get; set; }
        public int IdLoaiThayThe { get; set; }
        public int HieuLucNew { get; set; }
        public string CompletedBy { get; set; }
        public DateTime? CompletedDate { get; set; }
        public string PublicBy { set; get; }
        public DateTime? PublicDate { set; get; }
        public string CompletedName { set; get; }
        public string PublicName { set; get; }
    }
}