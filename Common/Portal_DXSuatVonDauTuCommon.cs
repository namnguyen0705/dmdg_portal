using System;
using System.Collections.Generic;

namespace Common
{
    public class Portal_DXSuatVonDauTuCommon
    {
        public int Id { get; set; }
        public string Ten { get; set; }
        public string SoBanHanh { get; set; }
        public DateTime? NgayBanHanh { get; set; }
        public DateTime? HieuLuc { get; set; }
        public string DuongDanFile { get; set; }
        public string ThamKhaoTen { get; set; }
        public string DuongDanFileEx { get; set; }
        public int IdCoQuanBanHanh { get; set; }
        public string TenCoQuanBanHanh { get; set; }
        public string NguoiGui { get; set; }
        public string TenTrangThai { get; set; }
        public int IdHieuLucDinhMuc { get; set; }
        public int IdTrangThai { get; set; }
        public IEnumerable<Portal_DXSuatVonDauTuTapTinCommon> ListFile { get; set; }
        public bool DaImportFile { get; set; }
        public DateTime? CreatedDate { set; get; }
        public DateTime? ThamKhaoDate { get; set; }
    }

    public class Portal_DXSuatVonDauTuTapTinCommon
    {
        public int Id { get; set; }

        public int IDSuatVonDauTu { get; set; }

        public string TapTin { get; set; }

        public string TenTapTin { get; set; }

        public string DungLuongTapTin { get; set; }
    }
}
