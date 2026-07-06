using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace WebAPI.Models
{
    public class csgf_FromDataViewModel
    {
        public Csgf_ChiSoGiaViewModel model { get; set; }
        public HttpPostedFileBase FileImport { get; set; }
        public List<HttpPostedFileBase> TapTinDinhKem { get; set; }
    }
}