using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace WebAPI.Models
{
    public class VanBanThayTheDinhMucChiPhiViewModel
    {
        public int Id { get; set; }
        public int Loai { get; set; }
        public int IdDinhMuc { get; set; }
        public int IdThayThe { get; set; }
    }
}