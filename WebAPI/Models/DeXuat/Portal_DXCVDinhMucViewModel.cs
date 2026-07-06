using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace WebAPI.Models.DeXuat
{
    public class Portal_DXCVDinhMucViewModel
    {
        public int Id { get; set; }
        public string Ma { get; set; }
        public string Ten { get; set; }
        public string DonVi { get; set; }
        public int IDChuongMuc { get; set; }
        public int TotalRow { get; set; }
    }
}