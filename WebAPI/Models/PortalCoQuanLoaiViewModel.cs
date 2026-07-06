using System;
using System.Collections.Generic;

namespace WebAPI.Models
{
    // Models returned by AccountController actions.

    public class PortalCoQuanLoaiViewModel
    {
        public int ID { get; set; }
        public int IDCoQuanBanHanh { get; set; }
        public int IDPortalDocumentCategory { get; set; }
    }
}
