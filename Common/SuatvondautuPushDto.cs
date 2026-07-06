using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Common
{
    public class SuatvondautuPushDto
    {
        public string Ten { get; set; }
        public string NgayBanHanh { get; set; }
        public string TenTinh { set; get; }
        public string MaTinh { set; get; }
        public string HieuLuc { set; get; }
        public string TenLoaiChiSoGia { set; get; }
        public string NguoiKy { set; get; }
        public string MoTa { set; get; }
        public string TapTin { set; get; }
        public int IDTinh { get; set; }
        public string NgayThangVanBan { get; set; }
        public int? NamGoc { get; set; }
        public int? IdDonViBanHanh { get; set; }
        public string NoiDung { get; set; }
        public string TrichYeu { get; set; }
        public bool? IsPublic { get; set; }
        public bool? ConHieuLuc { get; set; }
        public string TenTapTin { get; set; }
        public int? HieuLucNew { get; set; }
        public string Files { get; set; }
        public string IDUser { get; set; }

        public int IDSuatVonDauTu { get; set; }
        public string DonViBanHanh { get; set; }
        public string SoQuyetDinh { get; set; }
        public string MaHieu { set; get; }
        public int DungLuongTapTin { get; set; }
    }
}
