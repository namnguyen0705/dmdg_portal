using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;

namespace WebAPI.Models
{
    public class PortalDanhMucHuongDanViewModel
    {
        public int Id { set; get; }
        public int? ParentId { set; get; }
        public int? DisplayOrder { set; get; }
        [MaxLength(256)]
        public string Ten { set; get; }
        [MaxLength(256)]
        public string GhiChu { set; get; }
        public bool Status { set; get; }
        public List<PortalHuongDanViewModel> HuongDans { set; get; }
        public bool DaImportFile { get; set; }
    }
}