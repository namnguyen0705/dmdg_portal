using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;
using Common.Enums;

namespace WebAPI.Models
{
    public class PortalMenuViewModel
    {
        public int Id { set; get; }

        [Required]
        [MaxLength(256)]
        public string Name { set; get; }

        [MaxLength(500)]
        public string Description { set; get; }
        public string Controller { set; get; }
        [MaxLength(500)]
        public string Action { set; get; }
        public int? ParentId { set; get; }
        public int? DisplayOrder { set; get; }

        [MaxLength(256)]
        public string Url { set; get; }
        [MaxLength(256)]
        public string IconCss { set; get; }
        public bool Status { set; get; }
        public bool IsMenuChinh { set; get; }
        public bool IsMenuTraCuu { set; get; }
        public virtual List<PortalMenuViewModel> Childrens { set; get; }
    }
}