using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace WebAPI.Models.DienDan
{
    public class LikeViewModel
    {
        public int Id { set; get; }
        public int? IdBaiViet { set; get; }
        public int? IdBinhLuan { set; get; }
        public string IdUser { set; get; }
    }
}