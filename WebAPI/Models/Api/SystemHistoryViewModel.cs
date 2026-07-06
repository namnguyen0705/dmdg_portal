using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace WebAPI.Models.Api
{
    public class SystemHistoryViewModel
    {
        public int Id { get; set; }
        public string ChucNang { get; set; }
        public int HanhDong { get; set; }
        public string NoiDung { get; set; }
        public DateTime? NgayThucHien { get; set; }
        public string NguoiThucHien { get; set; }
        public int TotalRow { set; get; }
        public string UserName { set; get; }
    }
}