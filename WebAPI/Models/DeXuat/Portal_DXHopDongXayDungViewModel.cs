using Data.Models;
using System;
using System.Collections.Generic;
using System.Web;

namespace WebAPI.Models.DeXuat
{
    public class Portal_DXHopDongXayDungViewModel
    {
        public int Id { get; set; }
        public int TotalRow { get; set; }
        public string Ten { get; set; }
        public string SoBanHanh { get; set; }
        public string NgayBanHanh { get; set; }
        public string HieuLuc { get; set; }
        public string TenTinh { get; set; }
        public string DuongDanFile { get; set; }
        public string DuongDanFileEx { get; set; }
        public int IdCoQuanBanHanh { get; set; }
        public string TenCoQuanBanHanh { get; set; }
        public int IdHieuLucDinhMuc { get; set; }
        public int IdTrangThai { get; set; }
        public virtual Portal_DanhMucTrangThaiDinhMuc Portal_DanhMucTrangThaiDinhMuc { set; get; }
        public HttpPostedFileBase FileImport { get; set; }
        public List<HttpPostedFileBase> FileImportEx { get; set; }
        public List<Portal_FileDeXuat> ListFile { get; set; }
        public bool DaImportFile { get; set; }
        public int TongFile { get; set; }
        public string TapTin { set; get; }
        public string DuAn { set; get; }
        public string TongMucDauTu { set; get; }
        public string DiaDiem { set; get; }
    }
}