using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace WebAPI.Models
{
    public class BgBangGiaViewModel
    {
        public int IDBangGia { get; set; }

        public int? IDTinh { get; set; }

        public int? IDLoaiBangGia { get; set; }

        public string Ma { get; set; }

        public string Ten { get; set; }

        public int? IDBangVatLieu { get; set; }

        public int? IDBangNhanCong { get; set; }

        public int? IDBangMayThiCong { get; set; }
        public int? KieuBangGia { get; set; }
        public string TapTin { set; get; }
        public string MoTa { get; set; }
        public string NgayBanHanh { set; get; }
        public string NgayHieuLuc { set; get; }
        public string SoQD { set; get; }
        public string TenTinh { set; get; }
        public string TenLoaiBangGia { set; get; }
        public string HieuLuc { set; get; }
        public string TrichYeu { set; get; }
        public string NguoiKy { set; get; }
        public string TemDonViBanHanh { set; get; }
        public int? Nam { set; get; }
        public int? ThangQuy { set; get; }
        public int? Loai { set; get; }
        public int TotalRow { set; get; }
        public int TongFile { get; set; }
        public int? HieuLucNew { get; set; }
    }
}