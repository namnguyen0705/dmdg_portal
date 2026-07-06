using Data.Models;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;

namespace WebAPI.Models
{
    public class PortalCoQuanBanHanhViewModel
    {
        public int Id { set; get; }
        [MaxLength(256)]
        public string TenCoQuan { set; get; }
        [MaxLength(256)]
        public string DiaChi { set; get; }
        [MaxLength(256)]
        public string DienThoai { set; get; }
        [MaxLength(256)]
        public string Email { set; get; }
        public int? DisplayOrder { set; get; }
        [MaxLength(256)]
        public string GhiChu { set; get; }
        public bool Status { set; get; }

        public IEnumerable<PortalCoQuanLoai> ListLoaiVanBans { get; set; }
    }
}