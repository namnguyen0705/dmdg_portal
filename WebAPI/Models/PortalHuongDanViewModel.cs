using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;

namespace WebAPI.Models
{
    public class PortalHuongDanViewModel
    {
        public int Id { set; get; }
        public int? IdDanhMuc { set; get; }
        public int? DisplayOrder { set; get; }
        [MaxLength(256)]
        public string TenHuongDan { set; get; }
        public string NoiDung { set; get; }
        public bool Status { set; get; }
    }
}