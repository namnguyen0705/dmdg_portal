using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;

namespace WebAPI.Models
{
    public class PortalLinkWebViewModel
    {
        public int Id { set; get; }
        [MaxLength(256)]
        public string Name { set; get; }
        [MaxLength(256)]
        public string Url { set; get; }

        [MaxLength(256)]
        public string Image { set; get; }
        public int? DisplayOrder { set; get; }
        public string Description { set; get; }
        public int TypeLink { set; get; }
        public bool Status { set; get; }
        public DateTime CreatedDate { get; set; }

        public string ThoiGianDang { set; get; }
        public string ThoiGianHetHan { set; get; }
    }

    public class PortalLinkWebGetViewModel
    {
        public int Id { set; get; }
        [MaxLength(256)]
        public string Name { set; get; }
        [MaxLength(256)]
        public string Url { set; get; }

        [MaxLength(256)]
        public string Image { set; get; }
        public int? DisplayOrder { set; get; }
        public string Description { set; get; }
        public int TypeLink { set; get; }
        public bool Status { set; get; }
        public DateTime CreatedDate { get; set; }

        public DateTime? ThoiGianDang { set; get; }
        public DateTime? ThoiGianHetHan { set; get; }
    }
}