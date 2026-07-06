using System;
using System.Collections.Generic;

namespace Common
{
    public class Portal_DinhMucCommon
    {
        public int Id { get; set; }
        public string TenDinhMuc { get; set; }
        public string SoBanHanh { get; set; }
        public DateTime? NgayBanHanh { get; set; }
        public DateTime? HieuLuc { get; set; }
        public string DuongDanFile { get; set; }
        public string DuongDanFileEx { get; set; }
        public int IdCoQuanBanHanh { get; set; }
        public string TenCoQuanBanHanh { get; set; }
        public int IdHieuLucDinhMuc { get; set; }
        public int IdTrangThaiDinhMuc { get; set; }
        public int IdLoaiDinhMuc { get; set; }
        public bool DaImportFile { get; set; }
        public string NguoiGui { get; set; }
        public string TenTrangThai { get; set; }

        public List<ListFileDeXuatCommon> ListFile { get; set; }
    }

    public class ListFileDeXuatCommon
    {
        public int Id { get; set; }
        public string DuongDanFile { get; set; }
        public string TenFile { get; set; }
        public bool IsExcel { get; set; }
        public bool DaImport { get; set; }
    }
}
