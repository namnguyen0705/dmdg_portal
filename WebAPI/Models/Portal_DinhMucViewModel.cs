using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using Data.Abstract;
using Data.Models;

namespace WebAPI.Models
{
    public class Portal_DinhMucViewModel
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
        public List<Portal_CongViecDinhMucViewModel> CongViecDinhMucs { get; set; }
        public HttpPostedFileBase FileImport { get; set; }
        public HttpPostedFileBase FileImportEx { get; set; }
    }
}