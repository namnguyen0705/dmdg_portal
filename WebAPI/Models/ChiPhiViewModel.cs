using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace WebAPI.Models
{
    public class ChiPhiViewModel
    {
        public int IDChiPhi { set; get; }
        public string Ma { set; get; }
        public string Ten { set; get; }
        public string MoTa { set; get; }
        public int? IDDinhMuc { set; get; }
        public int? IDChuongMucDinhMuc { set; get; }
    }
}