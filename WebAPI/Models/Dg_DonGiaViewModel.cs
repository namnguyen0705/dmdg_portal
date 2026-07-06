using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace WebAPI.Models
{
    public class Dg_DonGiaViewModel
    {
        public int IDDonGia { get; set; }

        public int? IDTinh { get; set; }

        public int? IDDinhMuc { get; set; }

        public int? IDBangGia { get; set; }

        public int? IDLoaiDonGia { get; set; }

        public string Ma { get; set; }
        public string SoHieu { set; get; }

        public string Ten { get; set; }

        public bool? TheoMau { get; set; }
        public bool? IsPublic { get; set; }
        public string SoQuyetDinh { get; set; }

        public string NgayBanHanh { get; set; }
        public string NgayHieuLuc { get; set; }
        public string TapTin { set; get; }
        public string TenTinh { set; get; }
        public string TenLoaiDonGia { set; get; }
        public string HieuLuc { set; get; }
        public string TrichYeu { set; get; }
        public int TotalRow { set; get; }
        public string MoTa { set; get; }
        public string NguoiKy { set; get; }
        public string TemDonViBanHanh { set; get; }
        public int TongFile { get; set; }
        public int IDThayTheDonGia { get; set; }
        public virtual Dg_DonGiaViewModel ThayTheDonGia { get; set; }
        public IEnumerable<Dg_DonGiaViewModel> DuocThayTheDonGia { get; set; }
        public int HieuLucNew { get; set; }
    }
}