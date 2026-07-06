using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;

namespace WebAPI.Models
{
    public class PortalLibraryViewModel
    {
        public PortalLibraryViewModel()
        {
            PortalLibraryDetails = new List<PortalLibraryDetailViewModel>();
        }
        public int Id { set; get; }
        [MaxLength(128)]
        public string Name { set; get; }
        public string Alias { set; get; }
        public int Type { set; get; }
        [MaxLength(256)]
        public string Url { set; get; }
        [MaxLength(256)]
        public string ThumbnailImage { set; get; }
        public string Description { set; get; }
        public bool HomeFlag { set; get; }
        public bool Status { set; get; }
        public List<PortalLibraryDetailViewModel> PortalLibraryDetails { set; get; }
    }
}