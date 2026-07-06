using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace WebAPI.Models.DuAn
{
    public class HangMucCongTrinhViewModel
    {
        public int Id { set; get; }

        public int IdLoaiCongTrinh { get; set; }
        public string TenHangMuc { get; set; }

        public bool Status { get; set; }
    }
}