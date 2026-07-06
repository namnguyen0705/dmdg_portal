using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace WebAPI.Models
{
    public class PortalDocumentThayTheViewModel
    {
        public int Id { get; set; }
        public int IdVanBan { get; set; }
        public int IdVanBanThayThe { get; set; }
        public int? IdLoaiThayThe { get; set; }
    }

    public class PortalDocumentThayTheFullViewModel
    {
        public int Id { get; set; }
        public int IdVanBan { get; set; }
        public string TenVanBan { get; set; }
        public int IdVanBanThayThe { get; set; }
        public int? IdLoaiThayThe { get; set; }
    }
}