using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace WebAPI.Models
{
    public class TraCuuFilterViewModel
    {
        public int Nam { set; get; }
        public int NamBanHanh { set; get; }
        public string TenTinh { set; get; }
        public string TenDonViBanHanh { set; get; }
        public int IDTinh { set; get; }
        public int IdDonViBanHanh { set; get; }
    }
}