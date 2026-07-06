using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace WebAPI.Models
{
    public class Dm_ChuongMucDinhMucViewModel
    {
        public int IDChuongMucDinhMuc { get; set; }

        public string Ma { get; set; }

        public string Ten { get; set; }

        public int? IDDinhMuc { get; set; }

        public string MoTa { get; set; }

        public int? IDParent { get; set; }
        public List<Dm_ChuongMucDinhMucViewModel> ChuongMucs { set; get; }
        public List<ChiPhiViewModel> ChiPhis { set; get; }
    }
}