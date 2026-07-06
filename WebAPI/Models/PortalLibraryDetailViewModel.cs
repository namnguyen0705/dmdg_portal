using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace WebAPI.Models
{
    public class PortalLibraryDetailViewModel
    {
        public int Id { set; get; }
        public int IdLibrary { set; get; }
        public string Path { set; get; }
        public string Caption { set; get; }
        public string ThumbnailImage { set; get; }
        public int? DisplayOrder { set; get; }
    }
}