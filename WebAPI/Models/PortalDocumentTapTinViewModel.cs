using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace WebAPI.Models
{
    public class PortalDocumentTapTinViewModel
    {
        public int Id { get; set; }
        public int IdDocument { get; set; }
        public int IdTapTin { get; set; }
        public int IdFolder { get; set; }
        public string Name { get; set; }
        public string FilePath { get; set; }
    }
}