using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace WebAPI.Models
{
    public class Dc_dmTinhViewModel
    {
        public int  IDTinh { get; set; }

        public string Ma { get; set; }

        public string Ten { get; set; }
        public int IsTinh { get; set; }
        public int IsVung { get; set; }
        public int IdDanhMucKhuVuc { get; set; }
        public int TotalRow { set; get; }

        public string TenKhuVuc { set; get; }
    }
}